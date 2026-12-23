namespace CurrencyServer;

internal class Program
{
    static async Task Main(string[] args)
    {
        await CurrencyServer.StartServer();
    }
}
