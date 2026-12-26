namespace HackerNewsCrawler.Tests;

public class HackerNewsParserTests
{
    [Theory]
    [InlineData("126&nbsp;comments", 126)]
    [InlineData("1&nbsp;comment", 1)]
    [InlineData("discuss", 0)]
    public void Parse_ReadsStory(string commentsText, int expectedComments)
    {
        var html = SamplePage.With(SamplePage.Story(7, "Tips &amp; tricks", "322 points", commentsText));

        var entry = Assert.Single(HackerNewsParser.Parse(html));

        Assert.Equal(new Entry(7, "Tips & tricks", 322, expectedComments), entry);
    }

    [Fact]
    public void Parse_JobPost_HasNoPointsOrComments()
    {
        var html = SamplePage.With(SamplePage.JobPost(20, "Acme is hiring"));

        var entry = Assert.Single(HackerNewsParser.Parse(html));

        Assert.Equal(new Entry(20, "Acme is hiring", null, null), entry);
    }

    [Fact]
    public void Parse_ReturnsOnlyTheFirstThirtyEntries()
    {
        var rows = Enumerable.Range(1, 35)
            .Select(number => SamplePage.Story(number, $"Story {number}", "10 points", "discuss"))
            .ToArray();

        var entries = HackerNewsParser.Parse(SamplePage.With(rows));

        Assert.Equal(Enumerable.Range(1, 30), entries.Select(entry => entry.Number));
    }

    [Fact]
    public void Parse_PageWithoutEntries_Throws()
    {
        Assert.Throws<InvalidDataException>(() => HackerNewsParser.Parse("<html></html>"));
    }
}
