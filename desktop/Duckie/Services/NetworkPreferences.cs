using System.Net;

namespace Duckie.Services;

internal sealed class NetworkPreferences
{
    public string[] Apps { get; private set; } = new[] { "codex", "msedge" };
    public Dictionary<int, string> Labels { get; } = new();

    private static IEnumerable<string> Entries(string text) =>
        text.Split(',', '，').Select(s => s.Trim()).Where(s => s.Length != 0);

    internal static bool TryParse(string apps, string proxies, out NetworkPreferences result)
    {
        result = new NetworkPreferences
        {
            Apps = Entries(apps).Select(s => s.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)
                ? s.Substring(0, s.Length - 4) : s).Where(s => s.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase).ToArray()
        };
        foreach (var entry in Entries(proxies))
        {
            int split = entry.IndexOf('=');
            if (split < 1 || !int.TryParse(entry.Substring(0, split), out int port) ||
                port < 1 || port > 65535 || result.Labels.ContainsKey(port)) return false;
            string name = entry.Substring(split + 1).Trim();
            if (name.Length == 0) return false;
            result.Labels.Add(port, name);
        }
        return true;
    }

    internal static int? LocalProxyPort(string value)
    {
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) || uri.Port < 1) return null;
        if (uri.Host.Equals("localhost", StringComparison.OrdinalIgnoreCase) ||
            (IPAddress.TryParse(uri.DnsSafeHost, out var ip) && IPAddress.IsLoopback(ip)))
            return uri.Port;
        return null;
    }
}
