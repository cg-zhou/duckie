using Duckie.Services;
using Shouldly;
using System.IO;
using Xunit;

namespace Duckie.Tests.Updates;

[Trait("Category", "Integration")]
public class UpdateInstallationTests : TestDirectory
{
    private string Target => FilePath("Duckie.exe");
    private string Source => FilePath("new.exe");
    private string Backup => FilePath("backup.exe");

    public UpdateInstallationTests()
    {
        File.WriteAllText(Target, "old");
        File.WriteAllText(Source, "new");
    }

    [Fact]
    public void Replaces_file_and_removes_backup_after_confirmation()
    {
        UpdateService.ReplaceAndConfirm(Source, Target, Backup, () =>
        {
            File.ReadAllText(Target).ShouldBe("new");
            File.ReadAllText(Backup).ShouldBe("old");
            return true;
        });
        File.ReadAllText(Target).ShouldBe("new");
        File.Exists(Backup).ShouldBeFalse();
        File.Exists(Backup + ".new").ShouldBeFalse();
    }

    [Fact]
    public void Restores_old_file_when_startup_is_not_confirmed()
    {
        Should.Throw<IOException>(() => UpdateService.ReplaceAndConfirm(Source, Target, Backup, () => false));
        File.ReadAllText(Target).ShouldBe("old");
        File.Exists(Backup + ".new").ShouldBeFalse();
    }

    [Fact]
    public void Restores_old_file_when_startup_throws()
    {
        Should.Throw<IOException>(() => UpdateService.ReplaceAndConfirm(Source, Target, Backup, () => throw new IOException("Cannot start")));
        File.ReadAllText(Target).ShouldBe("old");
    }

    [Fact]
    public void Preserves_old_file_when_copy_fails()
    {
        Should.Throw<FileNotFoundException>(() => UpdateService.ReplaceAndConfirm(Source + ".missing", Target, Backup, () => true));
        File.ReadAllText(Target).ShouldBe("old");
        File.Exists(Backup).ShouldBeFalse();
    }

    [Fact]
    public void Receives_startup_confirmation_from_child_process() =>
        UpdateService.StartAndConfirm(typeof(UpdateInstallationTests).Assembly.Location).ShouldBeTrue();
}
