using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddTransient<IPaymentProcessor, MastercardProcessor>();
services.AddTransient<CheckoutService>();
var provider = services.BuildServiceProvider();

var checkoutService = provider.GetRequiredService<CheckoutService>();
checkoutService.Checkout(1250.50m);

interface IPaymentProcessor
{
    void ProcessPayment(decimal amount);
}

class VisaProcessor : IPaymentProcessor
{
    public void ProcessPayment(decimal amount)
    {
        Console.WriteLine($"Visa: списано {amount:F2} грн");
    }
}

class MastercardProcessor : IPaymentProcessor
{
    public void ProcessPayment(decimal amount)
    {
        Console.WriteLine($"Mastercard: списано {amount:F2} грн");
    }
}

class CheckoutService
{
    private readonly IPaymentProcessor _paymentProcessor;

    public CheckoutService(IPaymentProcessor paymentProcessor)
    {
        _paymentProcessor = paymentProcessor;
    }

    public void Checkout(decimal amount)
    {
        Console.WriteLine($"Оформлення замовлення на {amount:F2} грн");
        _paymentProcessor.ProcessPayment(amount);
    }
}
