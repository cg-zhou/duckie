using Duckie.Services;
using Shouldly;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Security.Cryptography;
using Xunit;

namespace Duckie.Tests.Updates;

[Trait("Category", "Integration")]
public class ArchiveValidationTests : TestDirectory
{
    private string Archive => FilePath("update.zip");
    private string Executable => FilePath("extracted.exe");

    private UpdateService.Release CreateArchive(string entryName = "Duckie.exe")
    {
        var binary = typeof(UpdateService).Assembly.Location;
        using (var zip = ZipFile.Open(Archive, ZipArchiveMode.Create)) zip.CreateEntryFromFile(binary, entryName);
        var version = typeof(UpdateService).Assembly.GetName().Version;
        var release = ReleaseValidationTests.ValidRelease();
        release.Version = $"{version.Major}.{version.Minor}.{version.Build}";
        release.Tag = "v" + release.Version;
        release.FileName = "Duckie-" + release.Tag + ".zip";
        release.DownloadUrl = "/downloads/" + release.Tag + "/" + release.FileName;
        release.Size = new FileInfo(Archive).Length;
        using (var sha = SHA256.Create())
        using (var file = File.OpenRead(Archive)) release.Sha256 = BitConverter.ToString(sha.ComputeHash(file)).Replace("-", "").ToLowerInvariant();
        return release;
    }

    [Fact]
    public void Extracts_valid_release_executable()
    {
        var release = CreateArchive();
        UpdateService.VerifyAndExtract(Archive, Executable, release);
        AssemblyName.GetAssemblyName(Executable).Version.ShouldBe(new Version(release.Version + ".0"));
    }

    [Fact]
    public void Rejects_wrong_checksum_before_extraction()
    {
        var release = CreateArchive();
        release.Sha256 = new string('0', 64);
        Should.Throw<InvalidDataException>(() => UpdateService.VerifyAndExtract(Archive, Executable, release));
        File.Exists(Executable).ShouldBeFalse();
    }

    [Fact]
    public void Rejects_wrong_size_before_extraction()
    {
        var release = CreateArchive();
        release.Size++;
        Should.Throw<InvalidDataException>(() => UpdateService.VerifyAndExtract(Archive, Executable, release));
        File.Exists(Executable).ShouldBeFalse();
    }

    [Theory]
    [InlineData("../Duckie.exe")]
    [InlineData("folder/Duckie.exe")]
    [InlineData("other.exe")]
    public void Rejects_unexpected_archive_entry(string entryName)
    {
        var release = CreateArchive(entryName);
        Should.Throw<InvalidDataException>(() => UpdateService.VerifyAndExtract(Archive, Executable, release));
        File.Exists(Executable).ShouldBeFalse();
    }
}
