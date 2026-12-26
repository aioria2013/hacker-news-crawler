# Hacker News Crawler

A console application that reads the first 30 entries from [Hacker News](https://news.ycombinator.com/), filters them by title length, and records each request in a SQLite database.

## Run it

You need the [.NET 11 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run --project src/HackerNewsCrawler
```

Then choose an option:

| Option | Result |
|---|---|
| 1 | All entries, in page order |
| 2 | Titles with more than five words, ordered by comments |
| 3 | Titles with five words or fewer, ordered by points |
| 4 | The last 10 usage records |
| 0 | Exit |

Run the tests with:

```bash
dotnet test
```

The tests do not need an internet connection.

## How it is organized

| File | Responsibility |
|---|---|
| `HackerNewsClient` | Downloads the page |
| `HackerNewsParser` | Turns the HTML into entries |
| `WordCounter` | Counts the words in a title |
| `EntryFilter` | Filters and orders the entries |
| `UsageRepository` | Saves and reads usage records |
| `ConsoleMenu` | Handles the options and shows the results |

If Hacker News changes its HTML, only the parser needs to change.

## Design decisions

- **Counting words:** titles are split by spaces, and a piece counts as a word only if it contains a letter or a number. "This is - a self-explained example" has five words.
- **Order:** the exercise does not specify a direction, so both filters go from highest to lowest. Ties keep the page order.
- **Missing values:** job posts have no points or comments. They are stored as `null` and shown as `-`, because "unknown" is different from zero. They appear last when ordering.
- **One download per run:** the page is downloaded once at startup. All filters work on the same 30 entries, and the site gets a single request. Restart the application to refresh the data.
- **SQLite:** it is a real database in a single file, with no server to install.
- **AngleSharp:** the page arrives as complete HTML, so a parser is enough and a browser is not needed.

## Usage data

Each time entries are requested, a row is added to the `usage` table in `usage.db`, created in the folder where you run the application:

| Column | Meaning |
|---|---|
| `requested_at` | Date and time of the request, in UTC |
| `filter` | `None`, `LongTitles` or `ShortTitles` |
| `result_count` | Number of entries returned |
