namespace HackerNewsCrawler.Tests;

internal sealed class TemporaryDatabase : IDisposable
{
    public string FilePath { get; } = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.db");

    public void Dispose() => File.Delete(FilePath);
}
