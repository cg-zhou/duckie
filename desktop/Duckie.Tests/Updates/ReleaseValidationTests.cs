using Duckie.Services;
using Shouldly;
using System.IO;
using Xunit;

namespace Duckie.Tests.Updates;

public class ReleaseValidationTests
{
    internal static UpdateService.Release ValidRelease() => new()
    {
        Version = "1.2.3", Tag = "v1.2.3", FileName = "Duckie-v1.2.3.zip",
        Size = 1024, Sha256 = new string('a', 64), Available = true,
        DownloadUrl = "/downloads/v1.2.3/Duckie-v1.2.3.zip"
    };

    [Fact]
    public void Accepts_valid_official_release() => Should.NotThrow(() => UpdateService.ValidateRelease(ValidRelease()));

    [Fact]
    public void Rejects_missing_release() => Should.Throw<InvalidDataException>(() => UpdateService.ValidateRelease(null));

    [Theory]
    [InlineData("https://github.com/example/update.zip")]
    [InlineData("//example.com/update.zip")]
    [InlineData("/downloads/v1.2.2/Duckie-v1.2.2.zip")]
    public void Rejects_external_or_mismatched_download(string url)
    {
        var release = ValidRelease();
        release.DownloadUrl = url;
        Should.Throw<InvalidDataException>(() => UpdateService.ValidateRelease(release));
    }

    [Theory]
    [InlineData("1.2")]
    [InlineData("1.2.3-preview")]
    [InlineData("../1.2.3")]
    public void Rejects_invalid_version(string version)
    {
        var release = ValidRelease();
        release.Version = version;
        Should.Throw<InvalidDataException>(() => UpdateService.ValidateRelease(release));
    }

    [Theory]
    [InlineData(0L)]
    [InlineData(-1L)]
    [InlineData(26214401L)]
    public void Rejects_invalid_size(long size)
    {
        var release = ValidRelease();
        release.Size = size;
        Should.Throw<InvalidDataException>(() => UpdateService.ValidateRelease(release));
    }

    [Fact]
    public void Rejects_unavailable_release()
    {
        var release = ValidRelease();
        release.Available = false;
        Should.Throw<InvalidDataException>(() => UpdateService.ValidateRelease(release));
    }
}
