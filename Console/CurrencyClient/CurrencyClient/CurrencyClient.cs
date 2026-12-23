using System.Net.Sockets;
using System.Text;

namespace CurrencyClient;

public class CurrencyClient
{
    public static async Task StartClient()
    {
        while (true)
        {
            TcpClient client = new TcpClient();
            Console.WriteLine("Enter 2 currency (or 'exit' to quit): ");
            string? message = Console.ReadLine();

            if (message == "exit" || string.IsNullOrEmpty(message))
            {
                Console.WriteLine("Exiting...");
                break;
            }

            try
            {

                await client.ConnectAsync("127.0.0.1", 8080);

                NetworkStream stream = client.GetStream();
                byte[] data = Encoding.UTF8.GetBytes(message);
                await stream.WriteAsync(data, 0, data.Length);

                byte[] buffer = new byte[1024];
                int receivedBytes = await stream.ReadAsync(buffer, 0, buffer.Length);
                if (receivedBytes == 0)
                {
                    Console.WriteLine("Server disconnected.");
                }
                else
                {
                    string response = Encoding.UTF8.GetString(buffer, 0, receivedBytes);
                    string timestamp = DateTime.Now.ToString("HH:mm");
                    Console.WriteLine($"{timestamp} from 127.0.0.1 get: {response}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                client.Close();
            }
        }
    }
}
