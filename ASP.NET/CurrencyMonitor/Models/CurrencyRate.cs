namespace CurrencyMonitor.Models;

public class CurrencyRate
{
    public int Id { get; set; }

    public string CurrencyCode { get; set; } = string.Empty;

    public decimal Rate { get; set; }

    public DateTime LastUpdated { get; set; }
}
