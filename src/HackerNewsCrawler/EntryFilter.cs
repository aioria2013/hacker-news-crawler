namespace HackerNewsCrawler;

public static class EntryFilter
{
    private const int WordLimit = 5;

    public static IReadOnlyList<Entry> Apply(IEnumerable<Entry> entries, FilterType filter) =>
        filter switch
        {
            FilterType.None => entries.ToList(),
            FilterType.LongTitles => entries
                .Where(HasLongTitle)
                .OrderByDescending(entry => entry.Comments)
                .ToList(),
            FilterType.ShortTitles => entries
                .Where(entry => !HasLongTitle(entry))
                .OrderByDescending(entry => entry.Points)
                .ToList(),
            _ => throw new ArgumentOutOfRangeException(nameof(filter), filter, "Unknown filter.")
        };

    private static bool HasLongTitle(Entry entry) =>
        WordCounter.Count(entry.Title) > WordLimit;
}
