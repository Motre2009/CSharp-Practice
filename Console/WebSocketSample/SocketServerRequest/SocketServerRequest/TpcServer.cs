using System.Net;
using System.Net.Sockets;
using System.Text;

namespace SocketServerRequest;

public class TpcServer
{
    public static async Task StartServer()
    {
        TcpListener listener = new TcpListener(IPAddress.Any, 8080);
        try
        {
            listener.Start();
            Console.WriteLine("Server is listening on port 8080...");

            while (true)
            {
                TcpClient? client = null;
                try
                {
                    client = await listener.AcceptTcpClientAsync();
                    IPEndPoint clientEndPoint = (IPEndPoint)client.Client.RemoteEndPoint!;
                    Console.WriteLine($"Client connected from {clientEndPoint.Address}");

                    using NetworkStream stream = client.GetStream();
                    byte[] buffer = new byte[1024];

                    int receivedBytes = await stream.ReadAsync(buffer); 
                    if (receivedBytes == 0)
                    {
                        Console.WriteLine("Client disconnected.");
                        continue;
                    }

                    string message = Encoding.UTF8.GetString(buffer, 0, receivedBytes);
                    string timestamp = DateTime.Now.ToString("HH:mm");
                    Console.WriteLine($"{timestamp} від {clientEndPoint.Address} отримано рядок: {message}");

                    string response = message.ToLower() switch
                    {
                        "time" => DateTime.Now.ToString("HH:mm:ss"),
                        "date" => DateTime.Now.ToString("yyyy-MM-dd"),
                        _ => "Invalid request. Please send 'time' or 'date'."
                    };

                    byte[] data = Encoding.UTF8.GetBytes(response);
                    await stream.WriteAsync(data);

                    Console.WriteLine($"Response sent to {clientEndPoint.Address}: {response}");
                }
                catch (SocketException ex)
                {
                    Console.WriteLine($"Socket error with client: {ex.Message} (Error code: {ex.SocketErrorCode})");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error with client: {ex.Message}");
                }
                finally
                {
                    client?.Close();
                }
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
            listener.Stop();
            Console.WriteLine("Server closed.");
        }
    }
}
