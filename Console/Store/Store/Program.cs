namespace Store;

internal class Program
{
    static void Main(string[] args)
    {
        using (Store myStore = new Store("Store #1", "1 Main Street", "Grocery", "Food Items", "Household Items", "Shoes"))
        {
            myStore.Print();
        } 

        Console.WriteLine("\nManual Dispose call:");

        Store anotherStore = new Store("Store #2", "5 Central Avenue", "Clothing", "N/A", "N/A", "N/A");
        anotherStore.Print();
        anotherStore.Dispose();
    }
}
