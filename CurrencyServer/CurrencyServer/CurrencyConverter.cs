namespace CurrencyServer;

public static class CurrencyConverter
{
    private static readonly Dictionary<string, double> Rates = new()
    {
        { "USD", 1.0 },
        { "EUR", 0.85 },
        { "GBP", 0.75 },
        { "JPY", 110.0 },
        { "AUD", 1.35 }
    };

    public static double Convert(string fromCurrency, string toCurrency, double amount)
    {
        if (!Rates.ContainsKey(fromCurrency) || !Rates.ContainsKey(toCurrency))
        {
            throw new ArgumentException("Unsupported currency.");
        }

        double fromRate = Rates[fromCurrency];
        double toRate = Rates[toCurrency];

        double usdAmount = amount / fromRate;
        double convertedAmount = usdAmount * toRate;

        return convertedAmount;
    }
}
