namespace SocketClient
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            await TcpClient.StartClient();
        }
    }
}
