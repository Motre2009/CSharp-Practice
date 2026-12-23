namespace Notify;

internal class Program
{
    static void Main()
    {
        Product laptop = new Product("Laptop", 100);

        var purchasing = new PurchasingDepartmentObserver(laptop.Quantity);
        var sales = new SalesDepartmentObserver(laptop.Quantity);
        var analytics = new AnalyticsObserver();

        laptop.Subscribe(purchasing);
        laptop.Subscribe(sales);
        laptop.Subscribe(analytics);

        Console.WriteLine("=== Quantity Change Demonstration ===");

        Console.WriteLine("\nDecreasing quantity to 5:");
        laptop.Quantity = 5;

        Console.WriteLine("\nIncreasing quantity to 100:");
        laptop.Quantity = 100;

        Console.WriteLine("\nSlight decrease to 90:");
        laptop.Quantity = 90;

        Console.WriteLine("\nUnsubscribing analytics system:");
        laptop.Unsubscribe(analytics);

        Console.WriteLine("\nDecreasing quantity to 3:");
        laptop.Quantity = 3;
    }
}