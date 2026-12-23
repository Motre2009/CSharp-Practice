namespace Notify;

class SalesDepartmentObserver : IObserver
{
    private int _lastKnownQuantity;

    public SalesDepartmentObserver(int initialQuantity)
    {
        _lastKnownQuantity = initialQuantity;
    }

    public void Update(Product product)
    {
        int quantityChange = product.Quantity - _lastKnownQuantity;
        if (quantityChange >= 50)
        {
            Console.WriteLine($"[Sales] Product '{product.Name}': quantity increased by {quantityChange}. Start promotion!");
        }
        _lastKnownQuantity = product.Quantity;
    }
}
