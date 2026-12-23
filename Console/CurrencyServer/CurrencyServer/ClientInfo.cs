namespace CurrencyServer;

public class ClientInfo 
{
    public int CurrentRequestCount { get; set; } = 0;
    public DateTime LastRequestTime { get; set; } = DateTime.MinValue;
}
