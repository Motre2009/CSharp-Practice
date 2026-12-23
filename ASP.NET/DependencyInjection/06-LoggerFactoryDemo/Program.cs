using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddTransient<ILogger>(provider => new FileLogger("logs.txt"));
var provider = services.BuildServiceProvider();

var logger = provider.GetRequiredService<ILogger>();
logger.Log("Система запущена");

interface ILogger
{
    void Log(string message);
}

class FileLogger : ILogger
{
    private readonly string _filePath;

    public FileLogger(string filePath)
    {
        _filePath = filePath;
    }

    public void Log(string message)
    {
        File.AppendAllText(_filePath, message + Environment.NewLine);
        Console.WriteLine($"Записано у {_filePath}: {message}");
    }
}
