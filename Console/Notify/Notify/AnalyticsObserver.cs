namespace Notify;

class AnalyticsObserver : IObserver
{
    public void Update(Product product)
    {
        Console.WriteLine($"[Analytics] Product '{product.Name}': new quantity = {product.Quantity}");
    }
}
