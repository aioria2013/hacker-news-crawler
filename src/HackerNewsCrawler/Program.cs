using System.Text;
using HackerNewsCrawler;

Console.OutputEncoding = Encoding.UTF8;

using var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("hacker-news-crawler/1.0");

try
{
    var entries = await new HackerNewsClient(httpClient).GetEntriesAsync();
    Console.WriteLine($"{entries.Count} entries loaded from Hacker News.");

    new ConsoleMenu(entries, new UsageRepository("usage.db"), Console.In, Console.Out).Run();
    return 0;
}
catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException or InvalidDataException)
{
    Console.Error.WriteLine($"Could not load Hacker News: {exception.Message}");
    return 1;
}
