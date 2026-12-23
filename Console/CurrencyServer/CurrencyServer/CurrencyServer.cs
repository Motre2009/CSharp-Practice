using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml;

namespace CurrencyServer;

public class CurrencyServer
{
    private static readonly Dictionary<string, ClientInfo> Clients = new();
    public static readonly int RequestLimit = 5;
    public static TimeSpan ResetTime = TimeSpan.FromMinutes(1);

    public static async Task StartServer()
    {
        TcpListener listener = new TcpListener(IPAddress.Any, 8080);

        try
        {
            listener.Start();
            Logger.Log("Currency Server started. Waiting for connections...");

            while (true)
            {
                TcpClient client = await listener.AcceptTcpClientAsync();

                _ = Task.Run(async() =>
                {
                    IPEndPoint? clientEndPoint = (IPEndPoint)client.Client.RemoteEndPoint;
                    Logger.Log($"Client connected: {clientEndPoint.Address}");

                    try
                    {
                        using NetworkStream stream = client.GetStream();
                        byte[] buffer = new byte[1024];

                        while (true)
                        {
                            int receivedBytes = await stream.ReadAsync(buffer, 0, buffer.Length);
                            if (receivedBytes == 0)
                                break;

                            string message = Encoding.UTF8.GetString(buffer, 0, receivedBytes).Trim();
                            Logger.Log($"Received from {clientEndPoint.Address}: {message}");

                            if (message == "exit")
                                break;

                            string clientKey = clientEndPoint.Address.ToString();
                            if (!Clients.ContainsKey(clientKey))
                            {
                                Clients[clientKey] = new ClientInfo();
                            }

                            var clientInfo = Clients[clientKey];

                            if ((DateTime.Now - clientInfo.LastRequestTime) >= ResetTime)
                            {
                                clientInfo.CurrentRequestCount = 0;
                            }

                            if (clientInfo.CurrentRequestCount >= RequestLimit)
                            {
                                string limitMessage = "Request limit exceeded. Please wait before making more requests.";
                                byte[] limitBytes = Encoding.UTF8.GetBytes(limitMessage + Environment.NewLine);
                                await stream.WriteAsync(limitBytes, 0, limitBytes.Length);

                                client.Close();
                                Logger.Log($"Client {clientEndPoint.Address} disconnected due to request limit.");
                                return;
                            }

                            string response = ProcessMessage(message);
                            clientInfo.CurrentRequestCount++;
                            clientInfo.LastRequestTime = DateTime.Now;

                            byte[] responseBytes = Encoding.UTF8.GetBytes(response + Environment.NewLine);
                            await stream.WriteAsync(responseBytes, 0, responseBytes.Length);
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Log($"Error: {ex.Message}");
                    }
                    finally
                    {
                        client.Close();
                        Logger.Log($"Client disconnected: {clientEndPoint.Address}");
                    }
                }
                );
            }
        }
        catch (Exception ex)
        {
            Logger.Log($"Server error: {ex.Message}");
        }
        finally
        {
            listener.Stop();
            Logger.Log("Currency Server stopped.");
        }
    }

    private static string ProcessMessage(string message)
    {
        string[] parts = message.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length < 2 || parts.Length > 3)
            return "Usage: <FROM> <TO> [AMOUNT]";

        string from = parts[0].ToUpper();
        string to = parts[1].ToUpper();
        double amount = 1;

        if (parts.Length == 3 && !double.TryParse(parts[2], out amount))
            return "Invalid amount format.";

        try
        {
            double result = CurrencyConverter.Convert(from, to, amount);
            return $"{amount} {from} = {result:F2} {to}";
        }
        catch (ArgumentException ex)
        {
            return ex.Message;
        }
    }
}
