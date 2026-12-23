namespace CurrencyServer;

public static class Logger
{
    private static readonly string LogFilePath = "server_log.txt";
    public static void Log(string message)
    {
        string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}";
        Console.WriteLine(line);
        File.AppendAllText(LogFilePath, line + Environment.NewLine);
    }
}