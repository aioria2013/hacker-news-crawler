using System.Globalization;
using Microsoft.Data.Sqlite;

namespace HackerNewsCrawler;

public sealed class UsageRepository
{
    private readonly string _connectionString;

    public UsageRepository(string databasePath)
    {
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath,
            Pooling = false
        }.ToString();

        CreateTable();
    }

    public void Save(UsageRecord record)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText =
            """
            INSERT INTO usage (requested_at, filter, result_count)
            VALUES ($requestedAt, $filter, $resultCount);
            """;
        command.Parameters.AddWithValue("$requestedAt", record.RequestedAt.ToUniversalTime().ToString("O", CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$filter", record.Filter.ToString());
        command.Parameters.AddWithValue("$resultCount", record.ResultCount);
        command.ExecuteNonQuery();
    }

    // Newest first.
    public IReadOnlyList<UsageRecord> GetRecent(int limit)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText =
            """
            SELECT requested_at, filter, result_count
            FROM usage
            ORDER BY id DESC
            LIMIT $limit;
            """;
        command.Parameters.AddWithValue("$limit", limit);

        using var reader = command.ExecuteReader();
        var records = new List<UsageRecord>();
        while (reader.Read())
        {
            records.Add(new UsageRecord(
                DateTimeOffset.Parse(reader.GetString(0), CultureInfo.InvariantCulture),
                Enum.Parse<FilterType>(reader.GetString(1)),
                reader.GetInt32(2)));
        }

        return records;
    }

    private void CreateTable()
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText =
            """
            CREATE TABLE IF NOT EXISTS usage (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                requested_at TEXT NOT NULL,
                filter TEXT NOT NULL,
                result_count INTEGER NOT NULL
            );
            """;
        command.ExecuteNonQuery();
    }

    private SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }
}
