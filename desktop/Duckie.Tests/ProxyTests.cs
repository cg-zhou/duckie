using Duckie.Services;
using System.IO;
using Xunit;

namespace Duckie.Tests;

public class ProxyTests : TestDirectory
{
    private const string Local = "http://127.0.0.1:8200";
    private const string Other = "http://127.0.0.1:8201";

    [Theory]
    [InlineData("npm", false, "registry=https://example.org/\r\nproxy=http://old:8000\r\n")]
    [InlineData("Yarn", false, "proxy \"http://old:8000\"\n")]
    [InlineData("Yarn", true, "httpProxy: \"http://old:8000\"\n")]
    [InlineData("NuGet", false, "<configuration><config><add key='http_proxy' value='http://old:8000'/><add key='http_proxy.user' value='sample'/></config></configuration>")]
    public void SwitchingPortsPreservesOriginal(string name, bool modern, string source)
    {
        var path = FilePath(name);
        File.WriteAllText(path, source);
        var settings = new PackageProxySettings(name, modern, path);
        var original = settings.Read();
        settings.Apply(Local);
        settings.Apply(Other);
        Assert.Equal(Other, settings.Read()[0]);
        settings.Restore();
        Assert.Equal(original, settings.Read());
        Assert.False(settings.CanRestore);
    }

    [Fact]
    public void RestoreKeepsUnrelatedEdits()
    {
        var path = FilePath("npm");
        var settings = new PackageProxySettings("npm", false, path);
        settings.Apply(Local);
        File.AppendAllText(path, "registry=https://example.org/\n");
        settings.Restore();
        Assert.Equal("registry=https://example.org/\n", File.ReadAllText(path));
    }

    [Fact]
    public void FailedSecondWriteRollsBackFirstFile()
    {
        var path = FilePath("classic");
        File.WriteAllText(path, "# keep\n");
        var first = new PackageProxySettings("Yarn", false, path);
        var second = new PackageProxySettings("Yarn", true, FilePath("modern"));
        Directory.CreateDirectory(FilePath("modern.duckie-proxy-backup"));
        Assert.ThrowsAny<IOException>(() => {
            PackageProxySettings.ApplyAll(new[] { first, second }, Local);
        });
        Assert.Equal("# keep\n", File.ReadAllText(path));
        Assert.False(first.CanRestore);
    }

    [Fact]
    public void ConflictDuringRestoreKeepsBothBackupsAndExternalChanges()
    {
        var a = new PackageProxySettings("Yarn", false, FilePath("a"));
        var b = new PackageProxySettings("Yarn", true, FilePath("b"));
        var files = new[] { a, b };
        PackageProxySettings.ApplyAll(files, Local);
        File.WriteAllText(FilePath("b"), "httpProxy: https://example.org/\n");
        Assert.Throws<IOException>(() => ProxyExitGuard.Resolve(files, ProxyExitGuard.Decision.Restore));
        Assert.Equal(Local, a.Read()[0]);
        Assert.Equal("https://example.org/", b.Read()[0]);
        Assert.True(a.CanRestore && b.CanRestore);
        Assert.Throws<IOException>(() => PackageProxySettings.ApplyAll(files, Other));
        Assert.Equal(Local, a.Read()[0]);
        a.Restore();
        Assert.Null(a.Read()[0]);
    }

    [Fact]
    public void ExitChoicesRespectSavedConfiguration()
    {
        var settings = new PackageProxySettings("npm", false, FilePath("npm"));
        var files = new[] { settings };
        settings.Apply(Local);
        Assert.False(ProxyExitGuard.Resolve(files, ProxyExitGuard.Decision.Cancel));
        Assert.Equal(Local, settings.Read()[0]);
        Assert.True(ProxyExitGuard.Resolve(files, ProxyExitGuard.Decision.Keep));
        Assert.True(settings.CanRestore);
        Assert.Equal(Local, settings.Read()[0]);
        Assert.True(ProxyExitGuard.Resolve(files, ProxyExitGuard.Decision.Restore));
        Assert.Null(settings.Read()[0]);
        Assert.False(settings.CanRestore);
    }

    [Fact]
    public void FailedApplyRemovesNewFileAndBackup()
    {
        var a = new PackageProxySettings("Yarn", false, FilePath("a"));
        var b = new PackageProxySettings("Yarn", true, FilePath("b"));
        Directory.CreateDirectory(FilePath("b"));
        Assert.ThrowsAny<IOException>(() => PackageProxySettings.ApplyAll(new[] { a, b }, Local));
        Assert.False(File.Exists(FilePath("a")));
        Assert.False(a.CanRestore || b.CanRestore);
    }

    [Fact]
    public void MalformedNuGetDoesNotOverwriteExistingFile()
    {
        var path = FilePath("NuGet.Config");
        File.WriteAllText(path, "<other/>");
        var settings = new PackageProxySettings("NuGet", false, path);
        Assert.Throws<IOException>(() => settings.Apply(Local));
        Assert.Equal("<other/>", File.ReadAllText(path));
        Assert.False(settings.CanRestore);
    }

    [Theory]
    [InlineData("npm", false)]
    [InlineData("NuGet", false)]
    [InlineData("Yarn", false)]
    [InlineData("Yarn", true)]
    public void DirectClearsOnlyProxySettingsAndOriginalCanBeRestored(string name, bool modern)
    {
        var file = new PackageProxySettings(name, modern, FilePath(name));
        file.Apply(Other);
        file.Apply(null);
        Assert.All(file.Read(), value => Assert.Null(value));
        file.Apply(Local);
        file.Restore();
        Assert.All(file.Read(), value => Assert.Null(value));
        Assert.False(file.CanRestore);
    }

    [Fact]
    public void ForwarderCanRestartOnSameLoopbackPort()
    {
        var probe = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, 0);
        probe.Start();
        var port = ((System.Net.IPEndPoint)probe.LocalEndpoint).Port;
        probe.Stop();
        using var service = new LocalProxyService();
        service.Start("http://127.0.0.1:8080", port);
        Assert.True(service.IsRunning);
        service.Dispose();
        Assert.False(service.IsRunning);
        service.Start("http://127.0.0.1:8080", port);
        Assert.True(service.IsRunning);
    }
}
