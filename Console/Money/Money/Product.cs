namespace Money;
class Product : Money
{
    private string _name;

    public Product(string name, int wholePart, int fractionalPart, string currency = "Hryvnia")
        : base(wholePart, fractionalPart, currency)
    {
        _name = name;
    }

    public void ReducePrice(int amount)
    {
        int newWholePart = GetWholePart() - amount;
        if (newWholePart < 0) newWholePart = 0;
        SetAmount(newWholePart, GetFractionalPart());
    }

    public void PrintProduct()
    {
        Console.Write($"Product: {_name}, Price: ");
        Print();
    }
}

