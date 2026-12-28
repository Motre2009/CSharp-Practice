using Dapper;
using Microsoft.Data.Sqlite;

namespace UserManagement.Tests;

public sealed class SqliteTestDatabase : IDisposable
{
    private readonly string _path;

    public string ConnectionString { get; }

    public SqliteTestDatabase()
    {
        _path = Path.Combine(Path.GetTempPath(), $"usermanagement_tests_{Guid.NewGuid():N}.db");
        ConnectionString = $"Data Source={_path};Pooling=False";

        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        connection.Execute("""
            CREATE TABLE Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Email TEXT NOT NULL UNIQUE,
                PasswordHash TEXT NOT NULL
            );
            """);
    }

    public void Dispose()
    {
        if (File.Exists(_path))
        {
            File.Delete(_path);
        }
    }
}
