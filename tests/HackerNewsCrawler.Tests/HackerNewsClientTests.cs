using System.Net;

namespace HackerNewsCrawler.Tests;

public class HackerNewsClientTests
{
    [Fact]
    public async Task GetEntriesAsync_RequestsFrontPageAndReturnsItsEntries()
    {
        var html = SamplePage.With(SamplePage.Story(1, "Rust in production", "410 points", "150&nbsp;comments"));
        var handler = new StubHandler(HttpStatusCode.OK, html);

        var entries = await new HackerNewsClient(new HttpClient(handler)).GetEntriesAsync();

        Assert.Equal("https://news.ycombinator.com/", handler.RequestedUrl);
        Assert.Equal([new Entry(1, "Rust in production", 410, 150)], entries);
    }

    [Fact]
    public async Task GetEntriesAsync_ServerError_Throws()
    {
        var client = new HackerNewsClient(new HttpClient(new StubHandler(HttpStatusCode.ServiceUnavailable, "")));

        await Assert.ThrowsAsync<HttpRequestException>(client.GetEntriesAsync);
    }

    private sealed class StubHandler(HttpStatusCode status, string content) : HttpMessageHandler
    {
        public string? RequestedUrl { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestedUrl = request.RequestUri?.ToString();
            return Task.FromResult(new HttpResponseMessage(status) { Content = new StringContent(content) });
        }
    }
}
