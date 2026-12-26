using CurrencyMonitor.Models;

namespace CurrencyMonitor.Repositories;

public class InMemoryUserRepository : IUserRepository
{
    private readonly List<User> _users =
    [
        new User { Id = 1, Name = "Олена Коваленко", Email = "olena.kovalenko@example.com" },
        new User { Id = 2, Name = "Андрій Мельник", Email = "andrii.melnyk@example.com" },
        new User { Id = 3, Name = "Марія Бондар", Email = "mariia.bondar@example.com" },
        new User { Id = 4, Name = "Іван Шевченко", Email = "ivan.shevchenko@example.com" }
    ];

    public Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = _users.FirstOrDefault(u => u.Id == id);
        return Task.FromResult(user);
    }
}
