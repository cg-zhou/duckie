using Duckie.Services;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;

if (args.Length == 2 && args[0] == "--update-ready")
{
    UpdateService.SignalReady(args);
    return;
}

var root = Path.Combine(Path.GetTempPath(), "DuckieUpdateTests-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(root);
try
{
    var target = Path.Combine(root, "Duckie.exe");
    var source = Path.Combine(root, "new.exe");
    var backup = Path.Combine(root, "backup.exe");
    File.WriteAllText(target, "old");
    File.WriteAllText(source, "new");
    UpdateService.ReplaceAndConfirm(source, target, backup, () => File.ReadAllText(target) == "new");
    Assert(File.ReadAllText(target) == "new" && !File.Exists(backup), "Successful replacement");
    File.WriteAllText(target, "old");
    Reject(() => UpdateService.ReplaceAndConfirm(source, target, backup, () => false));
    Assert(File.ReadAllText(target) == "old", "Startup timeout restores original");
    Reject(() => UpdateService.ReplaceAndConfirm(source, target, backup, () => throw new IOException("Cannot start")));
    Assert(File.ReadAllText(target) == "old", "Startup exception restores original");
    Reject(() => UpdateService.ReplaceAndConfirm(source + ".missing", target, backup, () => true));
    Assert(File.ReadAllText(target) == "old", "Copy failure preserves original");
    Assert(UpdateService.StartAndConfirm(typeof(UpdateService).Assembly.Location), "Child process startup acknowledgement");

    var zipPath = Path.Combine(root, "update.zip");
    var binary = Path.GetFullPath(args[0]);
    var version = System.Reflection.AssemblyName.GetAssemblyName(binary).Version;
    using (var zip = ZipFile.Open(zipPath, ZipArchiveMode.Create)) zip.CreateEntryFromFile(binary, "Duckie.exe");
    var release = new UpdateService.Release
    {
        Version = $"{version.Major}.{version.Minor}.{version.Build}",
        Available = true, Size = new FileInfo(zipPath).Length
    };
    release.Tag = "v" + release.Version;
    release.FileName = "Duckie-" + release.Tag + ".zip";
    release.DownloadUrl = "/downloads/" + release.Tag + "/" + release.FileName;
    using (var sha = SHA256.Create())
    using (var file = File.OpenRead(zipPath)) release.Sha256 = BitConverter.ToString(sha.ComputeHash(file)).Replace("-", "").ToLowerInvariant();
    UpdateService.VerifyAndExtract(zipPath, Path.Combine(root, "valid.exe"), release);
    Console.WriteLine("PASS: Valid release archive");
    var url = release.DownloadUrl;
    release.DownloadUrl = "https://github.com/evil.zip";
    Reject(() => UpdateService.ValidateRelease(release));
    release.DownloadUrl = url;
    release.Available = false;
    Reject(() => UpdateService.ValidateRelease(release));
    release.Available = true;
    release.Sha256 = new string('0', 64);
    Reject(() => UpdateService.VerifyAndExtract(zipPath, Path.Combine(root, "bad.exe"), release));
    Console.WriteLine("PASS: External download URL, unavailable release and invalid checksum rejected");
    if (args.Length > 1 && args[1] == "--online")
    {
        using var timeout = new System.Threading.CancellationTokenSource(TimeSpan.FromMinutes(2));
        var online = UpdateService.CheckAsync(timeout.Token).GetAwaiter().GetResult();
        var downloaded = UpdateService.PrepareAsync(online, null, timeout.Token).GetAwaiter().GetResult();
        Assert(File.Exists(downloaded), "Official website metadata, download and executable verification");
        Directory.Delete(Path.GetDirectoryName(downloaded), true);
    }
    Console.WriteLine("All update checks passed.");
}
finally { Directory.Delete(root, true); }

void Assert(bool condition, string name)
{
    if (!condition) throw new Exception(name);
    Console.WriteLine("PASS: " + name);
}
void Reject(Action action)
{
    try { action(); } catch (IOException) { return; } catch (InvalidDataException) { return; }
    throw new Exception("Expected operation to fail.");
}
