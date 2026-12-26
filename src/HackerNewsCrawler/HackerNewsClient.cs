namespace HackerNewsCrawler;

public sealed class HackerNewsClient(HttpClient httpClient)
{
    private static readonly Uri FrontPage = new("https://news.ycombinator.com/");

    public async Task<IReadOnlyList<Entry>> GetEntriesAsync()
    {
        var html = await httpClient.GetStringAsync(FrontPage);
        return HackerNewsParser.Parse(html);
    }
}
