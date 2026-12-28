using Moq;
using UserManagement.Core;
using UserManagement.Core.Models;

namespace UserManagement.Tests;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _repository = new();
    private readonly UserService _service;

    public UserServiceTests()
    {
        _service = new UserService(_repository.Object);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_HashesPasswordAndReturnsDto()
    {
        User? captured = null;
        _repository.Setup(r => r.CreateAsync(It.IsAny<User>()))
            .Callback<User>(user => captured = user)
            .ReturnsAsync(10);

        var result = await _service.CreateAsync(new CreateUserRequest
        {
            Name = "  Alice  ",
            Email = "  alice@example.com  ",
            Password = "secret1"
        });

        Assert.NotNull(captured);
        Assert.Equal("Alice", captured!.Name);
        Assert.Equal("alice@example.com", captured.Email);
        Assert.NotEqual("secret1", captured.PasswordHash);
        Assert.True(BCrypt.Net.BCrypt.Verify("secret1", captured.PasswordHash));

        Assert.Equal(10, result.Id);
        Assert.Equal("Alice", result.Name);
        Assert.Equal("alice@example.com", result.Email);
        _repository.Verify(r => r.CreateAsync(It.IsAny<User>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_SamePasswordForTwoUsers_ProducesDifferentHashes()
    {
        var hashes = new List<string>();
        _repository.Setup(r => r.CreateAsync(It.IsAny<User>()))
            .Callback<User>(user => hashes.Add(user.PasswordHash))
            .ReturnsAsync(1);

        var request = new CreateUserRequest
        {
            Name = "Alice",
            Email = "alice@example.com",
            Password = "secret1"
        };

        await _service.CreateAsync(request);
        await _service.CreateAsync(request);

        Assert.Equal(2, hashes.Count);
        Assert.NotEqual(hashes[0], hashes[1]);
    }

    [Fact]
    public async Task CreateAsync_NullRequest_ThrowsArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _service.CreateAsync(null!));

        _repository.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(null, "alice@example.com", "secret1")]
    [InlineData("", "alice@example.com", "secret1")]
    [InlineData("   ", "alice@example.com", "secret1")]
    [InlineData("Alice", null, "secret1")]
    [InlineData("Alice", "", "secret1")]
    [InlineData("Alice", "   ", "secret1")]
    [InlineData("Alice", "not-an-email", "secret1")]
    [InlineData("Alice", "alice@", "secret1")]
    [InlineData("Alice", "alice@example.com", null)]
    [InlineData("Alice", "alice@example.com", "")]
    [InlineData("Alice", "alice@example.com", "   ")]
    [InlineData("Alice", "alice@example.com", "12345")]
    public async Task CreateAsync_InvalidData_ThrowsArgumentException_AndDoesNotCallRepository(
        string? name, string? email, string? password)
    {
        var request = new CreateUserRequest
        {
            Name = name,
            Email = email,
            Password = password
        };

        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(request));

        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task CreateAsync_NameTooLong_ThrowsArgumentException_AndDoesNotCallRepository()
    {
        var request = new CreateUserRequest
        {
            Name = new string('a', 101),
            Email = "alice@example.com",
            Password = "secret1"
        };

        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(request));

        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsMappedDto()
    {
        _repository.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(new User
        {
            Id = 5,
            Name = "Alice",
            Email = "alice@example.com",
            PasswordHash = "stored-hash"
        });

        var result = await _service.GetByIdAsync(5);

        Assert.NotNull(result);
        Assert.Equal(5, result!.Id);
        Assert.Equal("Alice", result.Name);
        Assert.Equal("alice@example.com", result.Email);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenUserDoesNotExist()
    {
        _repository.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((User?)null);

        var result = await _service.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task GetByIdAsync_InvalidId_ThrowsArgumentOutOfRangeException(int id)
    {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _service.GetByIdAsync(id));

        _repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task GetAllAsync_ReturnsMappedDtos()
    {
        _repository.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<User>
        {
            new()
            {
                Id = 1,
                Name = "Alice",
                Email = "alice@example.com",
                PasswordHash = "hash-1"
            },
            new()
            {
                Id = 2,
                Name = "Bob",
                Email = "bob@example.com",
                PasswordHash = "hash-2"
            }
        });

        var result = await _service.GetAllAsync();

        Assert.Collection(result,
            user =>
            {
                Assert.Equal(1, user.Id);
                Assert.Equal("Alice", user.Name);
                Assert.Equal("alice@example.com", user.Email);
            },
            user =>
            {
                Assert.Equal(2, user.Id);
                Assert.Equal("Bob", user.Name);
                Assert.Equal("bob@example.com", user.Email);
            });
    }

    [Fact]
    public void UserDto_DoesNotExposePasswordHash()
    {
        Assert.Null(typeof(UserDto).GetProperty("PasswordHash"));
    }

    [Fact]
    public async Task UpdateAsync_ValidRequest_HashesPasswordAndDelegatesToRepository()
    {
        User? captured = null;
        _repository.Setup(r => r.UpdateAsync(It.IsAny<User>()))
            .Callback<User>(user => captured = user)
            .ReturnsAsync(true);

        var result = await _service.UpdateAsync(7, new UpdateUserRequest
        {
            Name = "  Alice Smith  ",
            Email = "  alice.smith@example.com  ",
            Password = "newsecret"
        });

        Assert.True(result);
        Assert.NotNull(captured);
        Assert.Equal(7, captured!.Id);
        Assert.Equal("Alice Smith", captured.Name);
        Assert.Equal("alice.smith@example.com", captured.Email);
        Assert.NotEqual("newsecret", captured.PasswordHash);
        Assert.True(BCrypt.Net.BCrypt.Verify("newsecret", captured.PasswordHash));
        _repository.Verify(r => r.UpdateAsync(It.IsAny<User>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsFalse_WhenRepositoryReturnsFalse()
    {
        _repository.Setup(r => r.UpdateAsync(It.IsAny<User>())).ReturnsAsync(false);

        var result = await _service.UpdateAsync(999, new UpdateUserRequest
        {
            Name = "Alice",
            Email = "alice@example.com",
            Password = "secret1"
        });

        Assert.False(result);
    }

    [Fact]
    public async Task UpdateAsync_NullRequest_ThrowsArgumentNullException()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _service.UpdateAsync(1, null!));

        _repository.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task UpdateAsync_InvalidId_ThrowsArgumentOutOfRangeException(int id)
    {
        var request = new UpdateUserRequest
        {
            Name = "Alice",
            Email = "alice@example.com",
            Password = "secret1"
        };

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _service.UpdateAsync(id, request));

        _repository.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(null, "alice@example.com", "secret1")]
    [InlineData("Alice", "not-an-email", "secret1")]
    [InlineData("Alice", "alice@example.com", "12345")]
    public async Task UpdateAsync_InvalidData_ThrowsArgumentException_AndDoesNotCallRepository(
        string? name, string? email, string? password)
    {
        var request = new UpdateUserRequest
        {
            Name = name,
            Email = email,
            Password = password
        };

        await Assert.ThrowsAsync<ArgumentException>(() => _service.UpdateAsync(1, request));

        _repository.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task DeleteAsync_DelegatesToRepositoryAndReturnsResult(bool repositoryResult)
    {
        _repository.Setup(r => r.DeleteAsync(5)).ReturnsAsync(repositoryResult);

        var result = await _service.DeleteAsync(5);

        Assert.Equal(repositoryResult, result);
        _repository.Verify(r => r.DeleteAsync(5), Times.Once);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task DeleteAsync_InvalidId_ThrowsArgumentOutOfRangeException(int id)
    {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _service.DeleteAsync(id));

        _repository.VerifyNoOtherCalls();
    }
}
