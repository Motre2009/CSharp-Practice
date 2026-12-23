using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace SocketClient;

public class TcpClient
{
    public static async Task StartClient()
    {
        var socketClient = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        var serverEndPoint = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 8080);

        try
        {
            await socketClient.ConnectAsync(serverEndPoint);
            Console.WriteLine("Connected to server.");

            var buffer = new byte[1024];

            while (true)
            {
                Console.Write("Enter message to send (or 'exit' to quit): ");
                string message = Console.ReadLine() ?? "";
                if (string.IsNullOrEmpty(message))
                    continue;

                byte[] dataToSend = Encoding.UTF8.GetBytes(message);
                await socketClient.SendAsync(dataToSend, SocketFlags.None);

                if (message.ToLower() == "exit")
                {
                    Console.WriteLine("Disconnecting...");
                    break;
                }

                int bytesRead = await socketClient.ReceiveAsync(buffer, SocketFlags.None);
                if (bytesRead == 0)
                {
                    Console.WriteLine("Server disconnected.");
                    break;
                }

                string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                string timestamp = DateTime.Now.ToString("HH:mm");
                Console.WriteLine($"{timestamp} of {serverEndPoint.Address} get: {response}");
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
            socketClient.Close();
            Console.WriteLine("Client closed.");
        }
    }
}