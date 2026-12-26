namespace HackerNewsCrawler;

public sealed record UsageRecord(DateTimeOffset RequestedAt, FilterType Filter, int ResultCount);
