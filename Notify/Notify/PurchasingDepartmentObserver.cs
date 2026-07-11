namespace Notify;

class PurchasingDepartmentObserver : IObserver
{
    private int _lastKnownQuantity;

    public PurchasingDepartmentObserver(int initialQuantity)
    {
        _lastKnownQuantity = initialQuantity;
    }

    public void Update(Product product)
    {
        if (product.Quantity < 10)
        {
            Console.WriteLine($"[Purchasing] Product '{product.Name}': quantity {product.Quantity}. Order new batch!");
        }
        _lastKnownQuantity = product.Quantity;
    }
}
