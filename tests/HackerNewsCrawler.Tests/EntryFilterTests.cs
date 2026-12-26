namespace HackerNewsCrawler.Tests;

public class EntryFilterTests
{
    private static readonly Entry[] Entries =
    [
        new(1, "A title with exactly six words", Points: 500, Comments: 10),
        new(2, "This is - a self-explained example", Points: 20, Comments: 900),
        new(3, "This title also has six words", Points: 5, Comments: 80),
        new(4, "Rust in production", Points: 410, Comments: 150),
        new(5, "Acme is hiring", Points: null, Comments: null),
        new(6, "Join our very small engineering team", Points: null, Comments: null)
    ];

    [Fact]
    public void Apply_LongTitles_KeepsMoreThanFiveWordsOrderedByComments()
    {
        Assert.Equal([3, 1, 6], NumbersFor(FilterType.LongTitles));
    }

    [Fact]
    public void Apply_ShortTitles_KeepsFiveWordsOrFewerOrderedByPoints()
    {
        Assert.Equal([4, 2, 5], NumbersFor(FilterType.ShortTitles));
    }

    [Fact]
    public void Apply_None_KeepsEveryEntryInPageOrder()
    {
        Assert.Equal([1, 2, 3, 4, 5, 6], NumbersFor(FilterType.None));
    }

    private static IEnumerable<int> NumbersFor(FilterType filter) =>
        EntryFilter.Apply(Entries, filter).Select(entry => entry.Number);
}
