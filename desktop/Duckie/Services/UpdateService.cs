using Duckie.Shared.Services.UserConfigs;
using Duckie.Shared.Utils;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;

namespace Duckie.Services;

internal static class UpdateService
{
    internal const string ReleasePage = "https://duckie.cg-zhou.top";
    private const long MaxSize = 25 * 1024 * 1024;
    private static readonly string Root = Path.Combine(Path.GetTempPath(), "DuckieUpdates");
    private static string CurrentExecutable => typeof(UpdateService).Assembly.Location;

    [DataContract]
    internal sealed class Release
    {
        [DataMember(Name = "version")] public string Version { get; set; }
        [DataMember(Name = "tag")] public string Tag { get; set; }
        [DataMember(Name = "fileName")] public string FileName { get; set; }
        [DataMember(Name = "sha256")] public string Sha256 { get; set; }
        [DataMember(Name = "size")] public long Size { get; set; }
        [DataMember(Name = "available")] public bool Available { get; set; }
        [DataMember(Name = "downloadUrl")] public string DownloadUrl { get; set; }
        public string Page => ReleasePage;
    }

    internal static HttpClientHandler CreateHandler(string address)
    {
        if (!UserConfig.IsValidUpdateProxy(address)) throw new ArgumentException(nameof(address));
        var handler = new HttpClientHandler { AllowAutoRedirect = false };
        if (address == "direct") handler.UseProxy = false;
        else if (address.Length > 0) handler.Proxy = new System.Net.WebProxy(address);
        return handler;
    }

    private static HttpClient CreateClient()
    {
        // Downloads stay on the official host, including when a server returns a redirect.
        var client = new HttpClient(CreateHandler(UserConfigService.Get().UpdateProxy)) { Timeout = TimeSpan.FromMinutes(3) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("Duckie/" + AppUtils.GetAppVersion());
        client.DefaultRequestHeaders.CacheControl = new System.Net.Http.Headers.CacheControlHeaderValue { NoCache = true };
        return client;
    }

    internal static void ValidateRelease(Release release)
    {
        if (release == null || !Regex.IsMatch(release.Version ?? "", @"^\d+\.\d+\.\d+$") ||
            !Version.TryParse(release.Version, out _) || release.Tag != "v" + release.Version ||
            release.FileName != "Duckie-" + release.Tag + ".zip" ||
            !Regex.IsMatch(release.Sha256 ?? "", "^[a-f0-9]{64}$") || release.Size <= 0 || release.Size > MaxSize ||
            !release.Available || release.DownloadUrl != "/downloads/" + release.Tag + "/" + release.FileName)
            throw new InvalidDataException("Invalid release metadata.");
    }

    internal static async Task<Release> CheckAsync(CancellationToken cancellation)
    {
        using var client = CreateClient();
        using var stream = new MemoryStream();
        await Download(client, ReleasePage + "/release.json", stream, 65536, null, cancellation);
        stream.Position = 0;
        var release = (Release)new DataContractJsonSerializer(typeof(Release)).ReadObject(stream);
        ValidateRelease(release);
        return release;
    }

    private static async Task Download(HttpClient client, string url, Stream output, long limit, IProgress<int> progress, CancellationToken cancellation)
    {
        using var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellation);
        response.EnsureSuccessStatusCode();
        using var input = await response.Content.ReadAsStreamAsync();
        var buffer = new byte[81920];
        long total = 0;
        int read;
        while ((read = await input.ReadAsync(buffer, 0, buffer.Length, cancellation)) != 0)
        {
            total += read;
            if (total > limit) throw new InvalidDataException("Download exceeds expected size.");
            await output.WriteAsync(buffer, 0, read, cancellation);
            progress?.Report((int)(total * 100 / limit));
        }
    }

    internal static async Task<string> PrepareAsync(Release release, IProgress<int> progress, CancellationToken cancellation)
    {
        ValidateRelease(release);
        var directory = Path.Combine(Root, Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            var archive = Path.Combine(directory, "update.zip");
            using (var client = CreateClient())
            using (var output = File.Create(archive))
                await Download(client, ReleasePage + release.DownloadUrl,
                    output, release.Size, progress, cancellation);
            var executable = Path.Combine(directory, "new.exe");
            await Task.Run(() => VerifyAndExtract(archive, executable, release), cancellation);
            return executable;
        }
        catch { DeleteDirectory(directory); throw; }
    }

    internal static void VerifyAndExtract(string archive, string executable, Release release)
    {
        ValidateRelease(release);
        if (new FileInfo(archive).Length != release.Size) throw new InvalidDataException("Download size mismatch.");
        using (var sha = SHA256.Create())
        using (var stream = File.OpenRead(archive))
            if (BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "").ToLowerInvariant() != release.Sha256)
                throw new InvalidDataException("Download checksum mismatch.");
        using (var zip = ZipFile.OpenRead(archive))
        {
            if (zip.Entries.Count != 1 || zip.Entries[0].FullName != "Duckie.exe" || zip.Entries[0].Length <= 0 || zip.Entries[0].Length > 100 * 1024 * 1024)
                throw new InvalidDataException("Unexpected archive contents.");
            zip.Entries[0].ExtractToFile(executable);
        }
        if (System.Reflection.AssemblyName.GetAssemblyName(executable).Name != "Duckie" ||
            System.Reflection.AssemblyName.GetAssemblyName(executable).Version != new Version(release.Version + ".0"))
            throw new InvalidDataException("Executable version mismatch.");
    }

    internal static void Install(string executable)
    {
        var directory = Path.GetDirectoryName(executable);
        var target = CurrentExecutable;
        // Test access before asking the running application to exit. Never request elevation.
        var probe = Path.Combine(Path.GetDirectoryName(target), Guid.NewGuid() + ".tmp");
        using (File.Create(probe)) { }
        File.Delete(probe);
        var helper = Path.Combine(directory, "Duckie.exe");
        File.Copy(target, helper);
        File.WriteAllLines(Path.Combine(directory, "target.txt"), new[] { target, Process.GetCurrentProcess().Id.ToString() });
        Process.Start(new ProcessStartInfo(helper, "--apply-update") { UseShellExecute = false });
        Application.Current.Shutdown();
    }

    internal static bool RunHelper(string[] args)
    {
        if (args.Length != 1 || args[0] != "--apply-update") return false;
        var directory = Path.GetDirectoryName(CurrentExecutable);
        string target = null;
        try
        {
            if (!string.Equals(Path.GetDirectoryName(directory), Root, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Updater must run from its temporary directory.");
            var plan = File.ReadAllLines(Path.Combine(directory, "target.txt"));
            target = Path.GetFullPath(plan[0]);
            var backup = Path.Combine(Path.GetDirectoryName(target), ".duckie-backup-" + Path.GetFileName(directory));
            try
            {
                using var parent = Process.GetProcessById(int.Parse(plan[1]));
                if (!parent.WaitForExit(30000)) throw new IOException("Duckie did not exit in time.");
            }
            catch (ArgumentException) { /* Parent has already exited. */ }
            ReplaceAndConfirm(Path.Combine(directory, "new.exe"), target, backup, () => StartAndConfirm(target));
        }
        catch (Exception ex)
        {
            MessageBox.Show("Update failed / 更新失败：\n" + ex.Message, "Duckie", MessageBoxButton.OK, MessageBoxImage.Error);
            if (target != null) try { Process.Start(new ProcessStartInfo(target) { UseShellExecute = true }); } catch { }
        }
        // The running helper cannot delete itself. A later normal startup cleans stale directories.
        return true;
    }

    internal static void ReplaceAndConfirm(string source, string target, string backup, Func<bool> confirm)
    {
        var staged = backup + ".new";
        bool replaced = false;
        try
        {
            File.Copy(source, staged);
            File.Replace(staged, target, backup);
            replaced = true;
            if (!confirm()) throw new IOException("The new version did not finish starting.");
        }
        catch
        {
            if (replaced)
            {
                try { File.Replace(backup, target, null); }
                catch (Exception rollback) { throw new IOException("Restore failed. Your previous version is saved at: " + backup, rollback); }
            }
            throw;
        }
        finally { try { File.Delete(staged); } catch { } }
        try { File.Delete(backup); } catch { }
    }

    internal static bool StartAndConfirm(string target)
    {
        var eventName = @"Local\DuckieUpdate-" + Guid.NewGuid().ToString("N");
        using var ready = new EventWaitHandle(false, EventResetMode.ManualReset, eventName);
        using var child = Process.Start(new ProcessStartInfo(target, "--update-ready " + eventName) { UseShellExecute = false, CreateNoWindow = true });
        if (!ready.WaitOne(TimeSpan.FromSeconds(45)))
        {
            if (!child.HasExited) { child.Kill(); child.WaitForExit(5000); }
            return false;
        }
        return true;
    }

    internal static void SignalReady(string[] args)
    {
        if (args.Length == 2 && args[0] == "--update-ready" && Regex.IsMatch(args[1], @"^Local\\DuckieUpdate-[a-f0-9]{32}$"))
            try { using var ready = EventWaitHandle.OpenExisting(args[1]); ready.Set(); } catch (WaitHandleCannotBeOpenedException) { }
    }

    internal static void Cleanup()
    {
        try
        {
            if (!Directory.Exists(Root)) return;
            foreach (var directory in Directory.GetDirectories(Root))
                if (Regex.IsMatch(Path.GetFileName(directory), "^[a-f0-9]{32}$") && Directory.GetLastWriteTimeUtc(directory) < DateTime.UtcNow.AddDays(-2))
                    DeleteDirectory(directory);
        }
        catch { }
    }

    private static void DeleteDirectory(string directory) { try { Directory.Delete(directory, true); } catch { } }
}
