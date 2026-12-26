namespace HackerNewsCrawler;

public static class WordCounter
{
    public static int Count(string title) =>
        title
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Count(token => token.Any(char.IsLetterOrDigit));
}
