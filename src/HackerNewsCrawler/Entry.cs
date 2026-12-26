namespace HackerNewsCrawler;

// Points and Comments are null when Hacker News does not show them (job posts, for example).
public sealed record Entry(int Number, string Title, int? Points, int? Comments);
