using CurrencyMonitor.Models;

namespace CurrencyMonitor.Services;

public class LogEmailService : IEmailService
{
    private readonly ILogger<LogEmailService> _logger;

    public LogEmailService(ILogger<LogEmailService> logger)
    {
        _logger = logger;
    }

    public Task SendCurrencyAlertAsync(
        User user,
        CurrencyRate rate,
        UserAlert alert,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        _logger.LogInformation(
            "Email sent to {Email}: {CurrencyCode} rate {Rate} reached target {TargetRate}",
            user.Email,
            rate.CurrencyCode,
            rate.Rate,
            alert.TargetRate);

        return Task.CompletedTask;
    }
}
