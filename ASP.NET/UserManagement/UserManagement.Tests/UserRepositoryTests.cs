using UserManagement.Core;
using UserManagement.Core.Models;

namespace UserManagement.Tests;

public class UserRepositoryTests : IDisposable
{
    private readonly SqliteTestDatabase _database = new();
    private readonly UserRepository _repository;

    public UserRepositoryTests()
    {
        _repository = new UserRepository(_database.ConnectionString);
    }

    public void Dispose()
    {
        _database.Dispose();
    }

    [Fact]
    public async Task CreateAsync_InsertsUserAndReturnsId()
    {
        var user = new User
        {
            Name = "Alice",
            Email = "alice@example.com",
            PasswordHash = "hashed-password"
        };

        var id = await _repository.CreateAsync(user);

        Assert.True(id > 0);
        var saved = await _repository.GetByIdAsync(id);
        Assert.NotNull(saved);
        Assert.Equal(id, saved!.Id);
        Assert.Equal("Alice", saved.Name);
        Assert.Equal("alice@example.com", saved.Email);
        Assert.Equal("hashed-password", saved.PasswordHash);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenUserDoesNotExist()
    {
        var user = await _repository.GetByIdAsync(999);

        Assert.Null(user);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllUsersOrderedById()
    {
        var firstId = await _repository.CreateAsync(new User
        {
            Name = "Alice",
            Email = "alice@example.com",
            PasswordHash = "hash-1"
        });
        var secondId = await _repository.CreateAsync(new User
        {
            Name = "Bob",
            Email = "bob@example.com",
            PasswordHash = "hash-2"
        });

        var users = await _repository.GetAllAsync();

        Assert.Collection(users,
            user =>
            {
                Assert.Equal(firstId, user.Id);
                Assert.Equal("Alice", user.Name);
                Assert.Equal("alice@example.com", user.Email);
                Assert.Equal("hash-1", user.PasswordHash);
            },
            user =>
            {
                Assert.Equal(secondId, user.Id);
                Assert.Equal("Bob", user.Name);
                Assert.Equal("bob@example.com", user.Email);
                Assert.Equal("hash-2", user.PasswordHash);
            });
    }

    [Fact]
    public async Task UpdateAsync_UpdatesExistingUserAndReturnsTrue()
    {
        var id = await _repository.CreateAsync(new User
        {
            Name = "Alice",
            Email = "alice@example.com",
            PasswordHash = "old-hash"
        });

        var updated = await _repository.UpdateAsync(new User
        {
            Id = id,
            Name = "Alice Smith",
            Email = "alice.smith@example.com",
            PasswordHash = "new-hash"
        });

        Assert.True(updated);
        var saved = await _repository.GetByIdAsync(id);
        Assert.NotNull(saved);
        Assert.Equal("Alice Smith", saved!.Name);
        Assert.Equal("alice.smith@example.com", saved.Email);
        Assert.Equal("new-hash", saved.PasswordHash);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsFalse_WhenUserDoesNotExist()
    {
        var updated = await _repository.UpdateAsync(new User
        {
            Id = 999,
            Name = "Ghost",
            Email = "ghost@example.com",
            PasswordHash = "hash"
        });

        Assert.False(updated);
    }

    [Fact]
    public async Task DeleteAsync_DeletesExistingUserAndReturnsTrue()
    {
        var id = await _repository.CreateAsync(new User
        {
            Name = "Alice",
            Email = "alice@example.com",
            PasswordHash = "hash"
        });

        var deleted = await _repository.DeleteAsync(id);

        Assert.True(deleted);
        Assert.Null(await _repository.GetByIdAsync(id));
        Assert.False(await _repository.DeleteAsync(id));
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenUserDoesNotExist()
    {
        var deleted = await _repository.DeleteAsync(999);

        Assert.False(deleted);
    }

    [Fact]
    public async Task Queries_UseSqlParameters_AndStoreSpecialCharactersLiterally()
    {
        const string name = "O'Brien; DROP TABLE Users; --";
        const string email = "o'brien@example.com";

        var id = await _repository.CreateAsync(new User
        {
            Name = name,
            Email = email,
            PasswordHash = "hash"
        });

        var saved = await _repository.GetByIdAsync(id);

        Assert.NotNull(saved);
        Assert.Equal(name, saved!.Name);
        Assert.Equal(email, saved.Email);
        Assert.Single(await _repository.GetAllAsync());
    }
}
