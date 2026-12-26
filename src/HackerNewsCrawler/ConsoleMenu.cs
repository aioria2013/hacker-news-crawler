namespace HackerNewsCrawler;

public sealed class ConsoleMenu(
    IReadOnlyList<Entry> entries,
    UsageRepository usageRepository,
    TextReader input,
    TextWriter output)
{
    private const int RecentUsageLimit = 10;

    public void Run()
    {
        while (true)
        {
            ShowOptions();

            switch (input.ReadLine()?.Trim())
            {
                case "1":
                    ShowEntries(FilterType.None);
                    break;
                case "2":
                    ShowEntries(FilterType.LongTitles);
                    break;
                case "3":
                    ShowEntries(FilterType.ShortTitles);
                    break;
                case "4":
                    ShowUsage();
                    break;
                case "0" or null:
                    return;
                default:
                    output.WriteLine("Please choose an option from the menu.");
                    break;
            }
        }
    }

    private void ShowOptions()
    {
        output.WriteLine();
        output.WriteLine("1. All entries");
        output.WriteLine("2. More than five words, by comments");
        output.WriteLine("3. Five words or fewer, by points");
        output.WriteLine("4. Recent usage");
        output.WriteLine("0. Exit");
        output.Write("> ");
    }

    private void ShowEntries(FilterType filter)
    {
        var requestedAt = DateTimeOffset.UtcNow;
        var results = EntryFilter.Apply(entries, filter);
        usageRepository.Save(new UsageRecord(requestedAt, filter, results.Count));

        output.WriteLine();
        output.WriteLine($"{"No.",4} {"Points",7} {"Comments",9}  Title");
        foreach (var entry in results)
        {
            output.WriteLine($"{entry.Number,4} {Format(entry.Points),7} {Format(entry.Comments),9}  {entry.Title}");
        }
    }

    private void ShowUsage()
    {
        output.WriteLine();
        foreach (var record in usageRepository.GetRecent(RecentUsageLimit))
        {
            output.WriteLine($"{record.RequestedAt:yyyy-MM-dd HH:mm:ss} UTC | {record.Filter} | {record.ResultCount} results");
        }
    }

    private static string Format(int? value) => value?.ToString() ?? "-";
}
