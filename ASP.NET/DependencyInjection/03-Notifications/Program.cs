using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddTransient<INotificationHandler, SmsHandler>();
services.AddTransient<INotificationHandler, PushNotificationHandler>();
var provider = services.BuildServiceProvider();

foreach (var handler in provider.GetServices<INotificationHandler>())
{
    handler.Send("Система оновлена");
}

interface INotificationHandler
{
    void Send(string message);
}

class SmsHandler : INotificationHandler
{
    public void Send(string message)
    {
        Console.WriteLine($"SMS: {message}");
    }
}

class PushNotificationHandler : INotificationHandler
{
    public void Send(string message)
    {
        Console.WriteLine($"Push: {message}");
    }
}
