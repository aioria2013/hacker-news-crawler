namespace HackerNewsCrawler.Tests;

public class WordCounterTests
{
    [Theory]
    [InlineData("This is - a self-explained example", 5)]
    [InlineData("C# - tips for clean code", 5)]
    [InlineData("Show HN: My first app - in C#", 7)]
    [InlineData("SQLite - the good parts", 4)]
    [InlineData("  Extra   spaces  ", 2)]
    [InlineData("- & /", 0)]
    [InlineData("", 0)]
    public void Count_IgnoresStandaloneSymbols(string title, int expected)
    {
        Assert.Equal(expected, WordCounter.Count(title));
    }
}
