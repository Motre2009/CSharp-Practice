using System.Net.Mail;
using UserManagement.Core.Models;

namespace UserManagement.Core;

public class UserService
{
    private readonly IUserRepository _repository;

    public UserService(IUserRepository repository)
    {
        _repository = repository;
    }

    public async Task<UserDto> CreateAsync(CreateUserRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var name = ValidateName(request.Name);
        var email = ValidateEmail(request.Email);
        var password = ValidatePassword(request.Password);

        var user = new User
        {
            Name = name,
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
        };

        var id = await _repository.CreateAsync(user);

        return new UserDto
        {
            Id = id,
            Name = user.Name,
            Email = user.Email
        };
    }

    public async Task<UserDto?> GetByIdAsync(int id)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(id, 1);

        var user = await _repository.GetByIdAsync(id);
        return user is null ? null : ToDto(user);
    }

    public async Task<IReadOnlyList<UserDto>> GetAllAsync()
    {
        var users = await _repository.GetAllAsync();
        return users.Select(ToDto).ToList();
    }

    public async Task<bool> UpdateAsync(int id, UpdateUserRequest request)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(id, 1);
        ArgumentNullException.ThrowIfNull(request);

        var name = ValidateName(request.Name);
        var email = ValidateEmail(request.Email);
        var password = ValidatePassword(request.Password);

        var user = new User
        {
            Id = id,
            Name = name,
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
        };

        return await _repository.UpdateAsync(user);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(id, 1);
        return await _repository.DeleteAsync(id);
    }

    private static UserDto ToDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email
        };
    }

    private static string ValidateName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name is required.");
        }

        name = name.Trim();
        if (name.Length > 100)
        {
            throw new ArgumentException("Name must not exceed 100 characters.");
        }

        return name;
    }

    private static string ValidateEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email is required.");
        }

        email = email.Trim();
        if (!MailAddress.TryCreate(email, out var address) || address.Address != email)
        {
            throw new ArgumentException("Email is invalid.");
        }

        return email;
    }

    private static string ValidatePassword(string? password)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentException("Password is required.");
        }

        if (password.Length < 6)
        {
            throw new ArgumentException("Password must be at least 6 characters long.");
        }

        return password;
    }
}
