namespace SocketClientRequest;

internal class Program
{
    static async Task Main(string[] args)
    {
        await TpcClient.StartClient();
    }
}
