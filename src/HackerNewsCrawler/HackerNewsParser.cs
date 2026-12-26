using AngleSharp.Dom;
using AngleSharp.Html.Parser;

namespace HackerNewsCrawler;

public static class HackerNewsParser
{
    private const int MaxEntries = 30;

    public static IReadOnlyList<Entry> Parse(string html)
    {
        using var document = new HtmlParser().ParseDocument(html);

        var entries = document
            .QuerySelectorAll("tr.athing")
            .Take(MaxEntries)
            .Select(ParseEntry)
            .ToList();

        return entries.Count > 0
            ? entries
            : throw new InvalidDataException("No entries found. The page layout may have changed.");
    }

    // Each entry uses two table rows: the first has the number and title,
    // and the next one has the points and comments.
    private static Entry ParseEntry(IElement titleRow)
    {
        var detailsRow = titleRow.NextElementSibling;

        return new Entry(
            Number: ReadNumber(titleRow.QuerySelector(".rank"))
                ?? throw new InvalidDataException("An entry has no number."),
            Title: titleRow.QuerySelector(".titleline > a")?.TextContent.Trim()
                ?? throw new InvalidDataException("An entry has no title."),
            Points: ReadNumber(detailsRow?.QuerySelector(".score")),
            Comments: ReadComments(detailsRow?.QuerySelector(".subline > a[href^='item?id=']")));
    }

    // Hacker News shows "discuss" instead of "0 comments".
    private static int? ReadComments(IElement? link) =>
        link?.TextContent.Trim() == "discuss" ? 0 : ReadNumber(link);

    // Keeps only the digits: "1." -> 1, "322 points" -> 322.
    private static int? ReadNumber(IElement? element)
    {
        var digits = string.Concat((element?.TextContent ?? "").Where(char.IsAsciiDigit));
        return int.TryParse(digits, out var number) ? number : null;
    }
}
