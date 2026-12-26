using CurrencyMonitor.Models;

namespace CurrencyMonitor.Repositories;

public class InMemoryUserAlertRepository : IUserAlertRepository
{
    private readonly List<UserAlert> _alerts =
    [
        new UserAlert { Id = 1, UserId = 1, CurrencyCode = "USD", TargetRate = 44.00m, IsActive = true },
        new UserAlert { Id = 2, UserId = 2, CurrencyCode = "USD", TargetRate = 44.00m, IsActive = true },
        new UserAlert { Id = 3, UserId = 3, CurrencyCode = "EUR", TargetRate = 50.00m, IsActive = true },
        new UserAlert { Id = 4, UserId = 4, CurrencyCode = "PLN", TargetRate = 12.00m, IsActive = false }
    ];

    public Task<IReadOnlyList<UserAlert>> GetActiveAlertsAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<UserAlert> activeAlerts = _alerts
            .Where(alert => alert.IsActive)
            .Select(alert => new UserAlert
            {
                Id = alert.Id,
                UserId = alert.UserId,
                CurrencyCode = alert.CurrencyCode,
                TargetRate = alert.TargetRate,
                IsActive = alert.IsActive
            })
            .ToList();

        return Task.FromResult(activeAlerts);
    }

    public Task DeactivateAsync(int alertId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var alert = _alerts.FirstOrDefault(a => a.Id == alertId);
        if (alert is not null)
        {
            alert.IsActive = false;
        }

        return Task.CompletedTask;
    }
}
