using Duckie.Services;
using Shouldly;
using System.IO;
using System.Threading;
using Xunit;

namespace Duckie.Tests.Updates;

public class UpdateDownloadTests
{
    [Fact(Explicit = true)]
    [Trait("Category", "Online")]
    public async Task Downloads_and_verifies_release_from_official_website()
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(2));
        var release = await UpdateService.CheckAsync(timeout.Token);
        var executable = await UpdateService.PrepareAsync(release, null, timeout.Token);
        try { File.Exists(executable).ShouldBeTrue(); }
        finally { Directory.Delete(Path.GetDirectoryName(executable), true); }
    }
}
