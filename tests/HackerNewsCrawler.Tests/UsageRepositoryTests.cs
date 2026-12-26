namespace HackerNewsCrawler.Tests;

public class UsageRepositoryTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 26, 18, 30, 0, TimeSpan.Zero);

    [Fact]
    public void GetRecent_ReturnsSavedRecordsNewestFirst()
    {
        using var database = new TemporaryDatabase();
        var first = new UsageRecord(Now, FilterType.LongTitles, 18);
        var second = new UsageRecord(Now.AddMinutes(1), FilterType.ShortTitles, 12);
        var repository = new UsageRepository(database.FilePath);
        repository.Save(first);
        repository.Save(second);

        Assert.Equal([second, first], repository.GetRecent(10));
        Assert.Equal([second], repository.GetRecent(1));
    }

    [Fact]
    public void Records_SurviveReopeningTheDatabase()
    {
        using var database = new TemporaryDatabase();
        var record = new UsageRecord(Now, FilterType.None, 30);
        new UsageRepository(database.FilePath).Save(record);

        Assert.Equal([record], new UsageRepository(database.FilePath).GetRecent(10));
    }
}
