namespace SocketServerRequest;

internal class Program
{
    static async Task Main(string[] args)
    {
        await TpcServer.StartServer();
    }
}
