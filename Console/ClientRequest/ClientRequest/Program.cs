using System.Net.Http;

namespace ClientRequest;

internal class Program
{
    static async Task Main(string[] args)
    {
        await HttpClientRequest.StartClient();
    }
}
