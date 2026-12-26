using CurrencyMonitor.Models;

namespace CurrencyMonitor.Repositories;

public interface ICurrencyRateRepository
{
    Task<IReadOnlyList<CurrencyRate>> GetRatesAsync(CancellationToken cancellationToken = default);
}
