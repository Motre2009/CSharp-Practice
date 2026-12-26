using CurrencyMonitor.Models;
using CurrencyMonitor.Repositories;

namespace CurrencyMonitor.Services;

public class CurrencyMonitoringService : BackgroundService
{
    private const int DefaultIntervalSeconds = 300;

    private readonly ICurrencyRateRepository _currencyRateRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUserAlertRepository _userAlertRepository;
    private readonly IEmailService _emailService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<CurrencyMonitoringService> _logger;

    public CurrencyMonitoringService(
        ICurrencyRateRepository currencyRateRepository,
        IUserRepository userRepository,
        IUserAlertRepository userAlertRepository,
        IEmailService emailService,
        IConfiguration configuration,
        ILogger<CurrencyMonitoringService> logger)
    {
        _currencyRateRepository = currencyRateRepository;
        _userRepository = userRepository;
        _userAlertRepository = userAlertRepository;
        _emailService = emailService;
        _configuration = configuration;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var interval = GetInterval();
        _logger.LogInformation(
            "Currency monitoring started. Check interval: {IntervalSeconds} seconds.",
            interval.TotalSeconds);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await CheckRatesAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while checking currency rates.");
            }

            try
            {
                await Task.Delay(interval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private TimeSpan GetInterval()
    {
        var configuredValue = _configuration["CurrencyMonitor:IntervalSeconds"];

        if (!int.TryParse(configuredValue, out var seconds) || seconds <= 0)
        {
            _logger.LogWarning(
                "Invalid or missing CurrencyMonitor:IntervalSeconds. Using default value {DefaultSeconds} seconds.",
                DefaultIntervalSeconds);
            seconds = DefaultIntervalSeconds;
        }

        return TimeSpan.FromSeconds(seconds);
    }

    private async Task CheckRatesAsync(CancellationToken cancellationToken)
    {
        var rates = await _currencyRateRepository.GetRatesAsync(cancellationToken);
        _logger.LogInformation(
            "Checking rates: {Rates}",
            string.Join(", ", rates.Select(rate => $"{rate.CurrencyCode}={rate.Rate:F2}")));

        var activeAlerts = await _userAlertRepository.GetActiveAlertsAsync(cancellationToken);
        var ratesByCode = rates.ToDictionary(rate => rate.CurrencyCode, StringComparer.OrdinalIgnoreCase);

        foreach (var alert in activeAlerts)
        {
            try
            {
                if (!ratesByCode.TryGetValue(alert.CurrencyCode, out var rate))
                {
                    _logger.LogWarning(
                        "Currency {CurrencyCode} was not found for alert {AlertId}.",
                        alert.CurrencyCode,
                        alert.Id);
                    continue;
                }

                if (rate.Rate < alert.TargetRate)
                {
                    continue;
                }

                var user = await _userRepository.GetByIdAsync(alert.UserId, cancellationToken);
                if (user is null)
                {
                    _logger.LogWarning(
                        "User {UserId} was not found for alert {AlertId}.",
                        alert.UserId,
                        alert.Id);
                    continue;
                }

                await _emailService.SendCurrencyAlertAsync(user, rate, alert, cancellationToken);
                await _userAlertRepository.DeactivateAsync(alert.Id, cancellationToken);

                _logger.LogInformation("Alert {AlertId} was deactivated after notification.", alert.Id);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while processing alert {AlertId}.", alert.Id);
            }
        }
    }
}
