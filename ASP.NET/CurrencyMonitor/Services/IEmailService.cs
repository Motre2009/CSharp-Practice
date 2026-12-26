using CurrencyMonitor.Models;

namespace CurrencyMonitor.Services;

public interface IEmailService
{
    Task SendCurrencyAlertAsync(
        User user,
        CurrencyRate rate,
        UserAlert alert,
        CancellationToken cancellationToken = default);
}
