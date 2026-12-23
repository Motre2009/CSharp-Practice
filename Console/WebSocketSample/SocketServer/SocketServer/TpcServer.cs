using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace SocketServer;

public class TpcServer
{
    public static async Task StartServer()
    {
        Socket socketServer = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        IPEndPoint ipEndPoint = new IPEndPoint(IPAddress.Any, 8080);

        try
        {
            socketServer.Bind(ipEndPoint);
            socketServer.Listen(1);
            Console.WriteLine("Server is listening on port 8080...");

            Socket clientSocket = await socketServer.AcceptAsync();
            var clientEndPoint = (IPEndPoint)clientSocket.RemoteEndPoint!;
            Console.WriteLine($"Client connected from {clientEndPoint.Address}");

            var buffer = new byte[1024];

            while (true)
            {
                int receivedBytes = await clientSocket.ReceiveAsync(buffer, SocketFlags.None);
                if (receivedBytes == 0)
                {
                    Console.WriteLine("Client disconnected.");
                    break;
                }

                string message = Encoding.UTF8.GetString(buffer, 0, receivedBytes);
                string timestamp = DateTime.Now.ToString("HH:mm");
                Console.WriteLine($"{timestamp} from {clientEndPoint.Address} get: {message}");

                string responseText = "Привіт, клієнт!";
                byte[] responseBytes = Encoding.UTF8.GetBytes(responseText);
                await clientSocket.SendAsync(responseBytes, SocketFlags.None);

                if (message.ToLower() == "exit")
                {
                    Console.WriteLine("Client requested disconnection.");
                    break;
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
            socketServer.Close();
            Console.WriteLine("Server closed.");
        }
    }
}
