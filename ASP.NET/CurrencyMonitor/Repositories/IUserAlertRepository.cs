using CurrencyMonitor.Models;

namespace CurrencyMonitor.Repositories;

public interface IUserAlertRepository
{
    Task<IReadOnlyList<UserAlert>> GetActiveAlertsAsync(CancellationToken cancellationToken = default);

    Task DeactivateAsync(int alertId, CancellationToken cancellationToken = default);
}
