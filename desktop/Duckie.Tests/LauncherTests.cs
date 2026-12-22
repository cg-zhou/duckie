using Duckie.Shared.Services.UserConfigs;
using Duckie.Windows.Services.Launcher;
using System.IO;
using Xunit;

namespace Duckie.Tests;

public class LauncherTests : IDisposable
{
    private readonly string root = Path.Combine(Path.GetTempPath(), "Duckie & " + Guid.NewGuid().ToString("N"));

    private LauncherConfig Script(string body)
    {
        Directory.CreateDirectory(root);
        var path = Path.Combine(root, "test script.ps1");
        File.WriteAllText(path, body);
        return new LauncherConfig { Name = "Example", Target = path, HideConsole = true };
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ScriptReceivesArgumentsAndWorkingDirectory(bool custom)
    {
        var item = Script("param([string]$Value)\nSet-Content -LiteralPath result.txt -Value $Value");
        item.Arguments = "-Value \"one & two\"";
        if (custom) item.WorkingDirectory = Directory.CreateDirectory(Path.Combine(root, "work dir")).FullName;
        await LauncherService.RunAsync(item);
        Assert.Equal("one & two", File.ReadAllText(Path.Combine(custom ? item.WorkingDirectory : root, "result.txt")).Trim());
    }

    [Fact]
    public async Task ScriptInterruptionDoesNotReportFailure()
    {
        await LauncherService.RunAsync(Script("exit -1073741510"));
    }

    [Fact]
    public async Task ScriptReportsExitCodeAndError()
    {
        var item = Script("[Console]::Error.WriteLine('example error')\nexit 27");
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => LauncherService.RunAsync(item));
        Assert.Contains("27", error.Message);
        Assert.Contains("example error", error.Message);
    }

    [Fact]
    public async Task MissingDirectoryPreventsLaunch()
    {
        var item = Script("exit 0");
        item.WorkingDirectory = Path.Combine(root, "missing");
        await Assert.ThrowsAsync<InvalidOperationException>(() => LauncherService.RunAsync(item));
    }

    public void Dispose()
    {
        if (Directory.Exists(root)) Directory.Delete(root, true);
    }
}
