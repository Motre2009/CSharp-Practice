namespace Money;
internal class Program
{
    static void Main()
    {
        Money money = new Money(100, 50, "Dollar");
        money.Print();

        money.SetAmount(25, 75);
        money.Print(); 

        Product product = new Product("Book", 150, 30, "Hryvnia");
        product.PrintProduct(); 

        product.ReducePrice(50);
        product.PrintProduct();

    }
}

