using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Duckie.Services;

internal sealed class PackageProxySettings
{
    public static readonly string[] Names = { "npm", "Yarn", "NuGet" };
    private readonly string path;
    private readonly string[] keys;
    private readonly string delimiter;

    public PackageProxySettings(string tool, bool modernYarn = false, string configPath = null)
    {
        string profile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        if (tool == "NuGet")
        {
            path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "NuGet", "NuGet.Config");
            keys = new[] { "http_proxy", "http_proxy.user", "http_proxy.password" };
        }
        else if (tool == "npm")
        {
            path = Environment.GetEnvironmentVariable("NPM_CONFIG_USERCONFIG");
            if (string.IsNullOrWhiteSpace(path)) path = Path.Combine(profile, ".npmrc");
            path = Path.GetFullPath(path);
            keys = new[] { "proxy", "https-proxy" };
            delimiter = "=";
        }
        else
        {
            path = Path.Combine(profile, modernYarn ? ".yarnrc.yml" : ".yarnrc");
            keys = modernYarn ? new[] { "httpProxy", "httpsProxy" } : new[] { "proxy", "https-proxy" };
            delimiter = modernYarn ? ": " : " ";
        }
        if (configPath != null) path = configPath;
    }

    public bool CanRestore => File.Exists(path + ".duckie-proxy-backup");

    private Regex KeyPattern(string key) => new(@"(?m)^" + Regex.Escape(key) +
        (delimiter == " " ? @"[ \t]+" : delimiter == "=" ? @"[ \t]*=[ \t]*" : @":[ \t]*") + @"([^\r\n]*)\r?$");

    private XDocument ReadXml() => File.Exists(path)
        ? XDocument.Load(path, LoadOptions.PreserveWhitespace)
        : new XDocument(new XElement("configuration"));

    private static bool HasKey(XElement element, string key) =>
        element.Name == "add" && string.Equals((string)element.Attribute("key"), key, StringComparison.OrdinalIgnoreCase);

    public string[] Read()
    {
        if (delimiter == null)
        {
            var config = ReadXml().Root?.Element("config");
            return keys.Select(key => (string)config?.Elements().LastOrDefault(element => HasKey(element, key))?.Attribute("value")).ToArray();
        }
        string source = File.Exists(path) ? File.ReadAllText(path) : "";
        return keys.Select(key =>
        {
            var matches = KeyPattern(key).Matches(source);
            return matches.Count == 0 ? null : matches[matches.Count - 1].Groups[1].Value.Trim().Trim('"', '\'');
        }).ToArray();
    }

    public void Apply(string address)
    {
        string[] expected = delimiter == null ? new[] { address, null, null } : new[] { address, address };
        string[] current = Read();
        if (current.SequenceEqual(expected)) return;
        if (CanRestore)
        {
            var prior = ReadBackup();
            if (!current.SequenceEqual(ReadBackupValues(prior, "Applied")))
                throw new IOException("The proxy settings changed outside Duckie. Restore or review the previous configuration first.");
        }
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        var backup = CanRestore ? ReadBackup() : new XElement("Proxy", CreateValues("Original", current));
        backup.Element("Applied")?.Remove();
        backup.Add(CreateValues("Applied", expected));
        var protectedBytes = System.Security.Cryptography.ProtectedData.Protect(
            Encoding.UTF8.GetBytes(backup.ToString()), null, System.Security.Cryptography.DataProtectionScope.CurrentUser);
        WriteAtomic(path + ".duckie-proxy-backup", protectedBytes);
        try { Write(expected); }
        catch
        {
            // A failed write leaves the original configuration in place.
            if (current.SequenceEqual(ReadBackupValues(backup, "Original"))) File.Delete(path + ".duckie-proxy-backup");
            else
            {
                backup.Element("Applied").ReplaceWith(CreateValues("Applied", current));
                WriteAtomic(path + ".duckie-proxy-backup", System.Security.Cryptography.ProtectedData.Protect(
                    Encoding.UTF8.GetBytes(backup.ToString()), null, System.Security.Cryptography.DataProtectionScope.CurrentUser));
            }
            throw;
        }
    }

    public void Restore()
    {
        var backup = ReadBackup();
        if (!Read().SequenceEqual(ReadBackupValues(backup, "Applied")))
            throw new IOException("The proxy settings changed outside Duckie. No settings were overwritten.");
        Write(ReadBackupValues(backup, "Original"));
        File.Delete(path + ".duckie-proxy-backup");
    }

    private XElement ReadBackup() => XElement.Parse(Encoding.UTF8.GetString(System.Security.Cryptography.ProtectedData.Unprotect(
        File.ReadAllBytes(path + ".duckie-proxy-backup"), null, System.Security.Cryptography.DataProtectionScope.CurrentUser)));

    private static XElement CreateValues(string name, string[] values) =>
        new(name, values.Select(value => new XElement("Value", value == null ? null : new XAttribute("value", value))));

    private static string[] ReadBackupValues(XElement backup, string name) =>
        backup.Element(name).Elements("Value").Select(value => (string)value.Attribute("value")).ToArray();

    private void Write(string[] values)
    {
        if (delimiter == null)
        {
            var xml = ReadXml();
            var root = xml.Root;
            if (root?.Name != "configuration") throw new IOException("Invalid NuGet.Config root.");
            var config = root.Element("config");
            if (config == null) { config = new XElement("config"); root.AddFirst(config); }
            for (int i = 0; i < keys.Length; i++)
            {
                config.Elements().Where(element => HasKey(element, keys[i])).Remove();
                if (values[i] != null) config.Add(new XElement("add", new XAttribute("key", keys[i]), new XAttribute("value", values[i])));
            }
            using var buffer = new MemoryStream();
            xml.Save(buffer, SaveOptions.DisableFormatting);
            WriteAtomic(path, buffer.ToArray());
            return;
        }

        string source = File.Exists(path) ? File.ReadAllText(path) : "";
        string newline = source.Contains("\r\n") ? "\r\n" : "\n";
        for (int i = 0; i < keys.Length; i++)
        {
            var pattern = KeyPattern(keys[i]);
            string line = values[i] == null ? null : keys[i] + delimiter +
                (delimiter == "=" ? values[i] : "\"" + values[i] + "\"");
            if (pattern.IsMatch(source))
            {
                if (line == null) source = new Regex(pattern.ToString() + @"\n?").Replace(source, "");
                else source = pattern.Replace(source, match => line + (match.Value.EndsWith("\r") ? "\r" : ""));
            }
            else if (line != null)
                source += (source.Length > 0 && !source.EndsWith("\n") ? newline : "") + line + newline;
        }
        WriteAtomic(path, Encoding.UTF8.GetBytes(source));
    }

    private static void WriteAtomic(string file, byte[] bytes)
    {
        string temporary = file + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllBytes(temporary, bytes);
            if (File.Exists(file)) File.Replace(temporary, file, null);
            else File.Move(temporary, file);
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
    }

    public static string Display(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return "—";
        return Uri.TryCreate(value, UriKind.Absolute, out var uri) && uri.Host.Length > 0
            ? uri.Scheme + "://" + uri.Authority : "•••";
    }
}
