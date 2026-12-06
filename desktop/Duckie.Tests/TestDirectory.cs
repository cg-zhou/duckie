using System.IO;

namespace Duckie.Tests;

public abstract class TestDirectory : IDisposable
{
    protected string DirectoryPath { get; } = Path.Combine(Path.GetTempPath(), "DuckieTests-" + Guid.NewGuid().ToString("N"));

    protected TestDirectory() => Directory.CreateDirectory(DirectoryPath);
    protected string FilePath(string name) => Path.Combine(DirectoryPath, name);
    public void Dispose() => Directory.Delete(DirectoryPath, true);
}
