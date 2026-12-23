using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddTransient<OrderService>();
services.AddTransient<IEmailSender, SmtpEmailSender>();
services.AddTransient<IInventoryCheck, LocalInventory>();
var provider = services.BuildServiceProvider();
var orderService = provider.GetService<OrderService>();

if (orderService is not null)
{
    orderService.ProcessOrder("Ноутбук");
}

interface IEmailSender
{
    void Send(string message);
}

interface IInventoryCheck
{
    bool IsAvailable(string product);
}

class SmtpEmailSender : IEmailSender
{
    public void Send(string message)
    {
        Console.WriteLine($"Email надіслано: {message}");
    }
}

class LocalInventory : IInventoryCheck
{
    public bool IsAvailable(string product)
    {
        Console.WriteLine($"Перевірка складу: {product}");
        return true;
    }
}

class OrderService
{
    private readonly IEmailSender _emailSender;
    private readonly IInventoryCheck _inventoryCheck;

    public OrderService(IEmailSender emailSender, IInventoryCheck inventoryCheck)
    {
        _emailSender = emailSender;
        _inventoryCheck = inventoryCheck;
    }

    public void ProcessOrder(string product)
    {
        if (_inventoryCheck.IsAvailable(product))
        {
            _emailSender.Send($"Замовлення на {product} прийнято");
        }
    }
}
