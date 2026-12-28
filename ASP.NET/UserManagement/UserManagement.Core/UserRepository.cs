using Dapper;
using Microsoft.Data.Sqlite;
using UserManagement.Core.Models;

namespace UserManagement.Core;

public class UserRepository : IUserRepository
{
    private readonly string _connectionString;

    public UserRepository(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("Connection string is required.", nameof(connectionString));
        }

        _connectionString = connectionString;
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        const string sql = "SELECT Id, Name, Email, PasswordHash FROM Users WHERE Id = @Id";
        return await connection.QuerySingleOrDefaultAsync<User>(sql, new { Id = id });
    }

    public async Task<IReadOnlyList<User>> GetAllAsync()
    {
        using var connection = new SqliteConnection(_connectionString);
        const string sql = "SELECT Id, Name, Email, PasswordHash FROM Users ORDER BY Id";
        var users = await connection.QueryAsync<User>(sql);
        return users.ToList();
    }

    public async Task<int> CreateAsync(User user)
    {
        using var connection = new SqliteConnection(_connectionString);
        const string sql = "INSERT INTO Users (Name, Email, PasswordHash) VALUES (@Name, @Email, @PasswordHash); SELECT last_insert_rowid();";
        var id = await connection.ExecuteScalarAsync<long>(sql, user);
        return (int)id;
    }

    public async Task<bool> UpdateAsync(User user)
    {
        using var connection = new SqliteConnection(_connectionString);
        const string sql = "UPDATE Users SET Name = @Name, Email = @Email, PasswordHash = @PasswordHash WHERE Id = @Id";
        var rows = await connection.ExecuteAsync(sql, user);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        const string sql = "DELETE FROM Users WHERE Id = @Id";
        var rows = await connection.ExecuteAsync(sql, new { Id = id });
        return rows > 0;
    }
}
