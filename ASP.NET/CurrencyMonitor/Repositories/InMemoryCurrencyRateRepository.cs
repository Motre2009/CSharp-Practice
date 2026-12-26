using CurrencyMonitor.Models;

namespace CurrencyMonitor.Repositories;

public class InMemoryCurrencyRateRepository : ICurrencyRateRepository
{
    private readonly Random _random = new();
    private readonly List<CurrencyRate> _rates =
    [
        new CurrencyRate { Id = 1, CurrencyCode = "USD", Rate = 43.50m, LastUpdated = DateTime.UtcNow },
        new CurrencyRate { Id = 2, CurrencyCode = "EUR", Rate = 47.20m, LastUpdated = DateTime.UtcNow },
        new CurrencyRate { Id = 3, CurrencyCode = "PLN", Rate = 11.40m, LastUpdated = DateTime.UtcNow }
    ];

    public Task<IReadOnlyList<CurrencyRate>> GetRatesAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var now = DateTime.UtcNow;

        foreach (var rate in _rates)
        {
            rate.Rate = rate.CurrencyCode switch
            {
                "USD" => Math.Round(44.00m + (decimal)_random.NextDouble() * 0.50m, 2),
                "EUR" => Math.Round(47.00m + (decimal)_random.NextDouble() * 0.80m, 2),
                "PLN" => Math.Round(11.20m + (decimal)_random.NextDouble() * 0.60m, 2),
                _ => rate.Rate
            };
            rate.LastUpdated = now;
        }

        IReadOnlyList<CurrencyRate> result = _rates
            .Select(rate => new CurrencyRate
            {
                Id = rate.Id,
                CurrencyCode = rate.CurrencyCode,
                Rate = rate.Rate,
                LastUpdated = rate.LastUpdated
            })
            .ToList();

        return Task.FromResult(result);
    }
}
