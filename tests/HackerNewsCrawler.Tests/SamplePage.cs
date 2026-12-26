namespace HackerNewsCrawler.Tests;

// Builds pages with the same HTML structure as Hacker News, so tests never need the network.
internal static class SamplePage
{
    public static string With(params string[] rows) =>
        $"<html><body><table>{string.Concat(rows)}</table></body></html>";

    public static string Story(int number, string title, string points, string comments) =>
        TitleRow(number, title) +
        $"""
        <tr><td colspan="2"></td><td class="subtext"><span class="subline">
          <span class="score">{points}</span> by <a href="user?id=someone">someone</a>
          <span class="age"><a href="item?id={number}">2 hours ago</a></span> |
          <a href="item?id={number}">{comments}</a>
        </span></td></tr>
        """;

    public static string JobPost(int number, string title) =>
        TitleRow(number, title) +
        $"""
        <tr><td colspan="2"></td><td class="subtext">
          <span class="age"><a href="item?id={number}">6 hours ago</a></span>
        </td></tr>
        """;

    private static string TitleRow(int number, string title) =>
        $"""
        <tr class="athing submission"><td class="title"><span class="rank">{number}.</span></td>
          <td class="title"><span class="titleline"><a href="https://example.com">{title}</a>
          <span class="sitebit comhead"> (<a href="from?site=example.com">example.com</a>)</span></span></td></tr>
        """;
}
