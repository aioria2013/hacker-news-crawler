namespace HackerNewsCrawler.Tests;

public class ConsoleMenuTests
{
    private static readonly Entry[] Entries =
    [
        new(1, "Rust in production", 410, 150),
        new(2, "Why I stopped using my phone at night", 80, 120)
    ];

    [Theory]
    [InlineData("1", FilterType.None, 2)]
    [InlineData("2", FilterType.LongTitles, 1)]
    [InlineData("3", FilterType.ShortTitles, 1)]
    public void Run_FilterOption_StoresUsage(string option, FilterType expectedFilter, int expectedCount)
    {
        using var database = new TemporaryDatabase();
        var repository = new UsageRepository(database.FilePath);

        Run(repository, option);

        var record = Assert.Single(repository.GetRecent(10));
        Assert.Equal(expectedFilter, record.Filter);
        Assert.Equal(expectedCount, record.ResultCount);
    }

    [Fact]
    public void Run_LongTitles_ShowsOnlyMatchingEntries()
    {
        using var database = new TemporaryDatabase();

        var output = Run(new UsageRepository(database.FilePath), "2");

        Assert.Contains("Why I stopped using my phone at night", output);
        Assert.DoesNotContain("Rust in production", output);
    }

    [Fact]
    public void Run_UnknownOption_StoresNothing()
    {
        using var database = new TemporaryDatabase();
        var repository = new UsageRepository(database.FilePath);

        var output = Run(repository, "9");

        Assert.Contains("Please choose an option", output);
        Assert.Empty(repository.GetRecent(10));
    }

    private static string Run(UsageRepository repository, string option)
    {
        var output = new StringWriter();
        new ConsoleMenu(Entries, repository, new StringReader($"{option}\n0\n"), output).Run();
        return output.ToString();
    }
}
