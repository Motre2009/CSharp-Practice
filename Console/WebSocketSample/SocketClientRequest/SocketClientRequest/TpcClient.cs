using System.Net;
using System.Net.Sockets;
using System.Text;

namespace SocketClientRequest;

public class TpcClient
{
    public static async Task StartClient()
    {
        while (true)
        {
            TcpClient client = new TcpClient();
            try
            {
                Console.Write("Enter 'time' or 'date' (or 'exit' to quit): ");
                string message = Console.ReadLine() ?? "";
                if (message.ToLower() == "exit" || string.IsNullOrWhiteSpace(message))
                {
                    Console.WriteLine("Client exiting.");
                    break;
                }

                if (message.ToLower() != "time" && message.ToLower() != "date")
                {
                    Console.WriteLine("Invalid input. Please enter 'time' or 'date'.");
                    continue;
                }

                await client.ConnectAsync("127.0.0.1", 8080);
                Console.WriteLine("Connected to server.");

                using NetworkStream stream = client.GetStream();
                byte[] data = Encoding.UTF8.GetBytes(message);
                await stream.WriteAsync(data); 

                byte[] buffer = new byte[1024];
                int receivedBytes = await stream.ReadAsync(buffer);
                if (receivedBytes == 0)
                {
                    Console.WriteLine("Server disconnected.");
                }
                else
                {
                    string response = Encoding.UTF8.GetString(buffer, 0, receivedBytes);
                    string timestamp = DateTime.Now.ToString("HH:mm");
                    Console.WriteLine($"{timestamp} від 127.0.0.1 отримано рядок: {response}");
                }
            }
            catch (SocketException ex)
            {
                Console.WriteLine($"Socket error: {ex.Message} (Error code: {ex.SocketErrorCode})");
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