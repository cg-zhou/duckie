using Duckie.Shared.Services.UserConfigs;
using Duckie.Shared.Utils.Localization;
using Duckie.Shared.Utils.Ui;
using Duckie.Utils.HotKeys;
using System.Diagnostics;
using System.IO;

namespace Duckie.Windows.Services.Launcher;

public class LauncherService : IHotKeyService
{
    public IEnumerable<HotKeyAction> Register() => (UserConfigService.Get().Launchers ?? []).Select(CreateAction);
    public static HotKeyAction CreateAction(LauncherConfig item) => new(
        "launcher." + item.Id, LocKey.HotKey_LaunchTarget, new HotKeyBinding(),
        async () => { try { await LaunchAsync(item.Id); } catch (Exception ex) { UiUtils.Warning(ex.Message, LocKey.Launcher_LaunchFailed.Text()); } }, true, displayName: item.Name);
    public static Task LaunchAsync(string id)
    {
        var item = (UserConfigService.Get().Launchers ?? []).FirstOrDefault(x => x.Id == id)
            ?? throw new InvalidOperationException(LocKey.Launcher_NotFound.Text());
        return RunAsync(item);
    }

    public static async Task RunAsync(LauncherConfig item)
    {
        var target = Environment.ExpandEnvironmentVariables(item.Target ?? "");
        if (!Path.IsPathRooted(target) || !File.Exists(target))
            throw new InvalidOperationException(LocKey.Launcher_TargetMissing.Text());

        var directory = string.IsNullOrWhiteSpace(item.WorkingDirectory)
            ? Path.GetDirectoryName(target)
            : Environment.ExpandEnvironmentVariables(item.WorkingDirectory);
        if (!Path.IsPathRooted(directory) || !Directory.Exists(directory))
            throw new InvalidOperationException(LocKey.Launcher_InvalidDirectory.Text());

        var script = Path.GetExtension(target).Equals(".ps1", StringComparison.OrdinalIgnoreCase);
        var executable = Path.GetExtension(target).Equals(".exe", StringComparison.OrdinalIgnoreCase);
        var info = new ProcessStartInfo
        {
            FileName = script ? PowerShellPath() : target,
            Arguments = script ? $"-NoLogo -NoProfile -File \"{target}\" {item.Arguments}" : item.Arguments,
            WorkingDirectory = directory,
            UseShellExecute = !script && !executable,
            CreateNoWindow = item.HideConsole,
            RedirectStandardError = script
        };
        if (info.UseShellExecute && item.HideConsole)
            info.WindowStyle = ProcessWindowStyle.Hidden;

        using var process = Process.Start(info);
        if (!script) return;

        // Drain stderr even after reaching the dialog limit so the script cannot block.
        var error = new System.Text.StringBuilder();
        var buffer = new char[1024];
        int count;
        while ((count = await process.StandardError.ReadAsync(buffer, 0, buffer.Length).ConfigureAwait(false)) > 0)
            error.Append(buffer, 0, Math.Min(count, 4096 - error.Length));
        await Task.Run(process.WaitForExit).ConfigureAwait(false);
        const int statusControlCExit = unchecked((int)0xC000013A);
        if (process.ExitCode != 0 && process.ExitCode != statusControlCExit)
            throw new InvalidOperationException(LocKey.Launcher_ScriptFailed.Text(item.Name, process.ExitCode)
                + Environment.NewLine + error.ToString().Trim());
    }

    private static string PowerShellPath()
    {
        var pwsh = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"PowerShell\7\pwsh.exe");
        return File.Exists(pwsh) ? pwsh : Path.Combine(Environment.SystemDirectory, @"WindowsPowerShell\v1.0\powershell.exe");
    }
}
