using CurrencyMonitor.Models;

namespace CurrencyMonitor.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}
