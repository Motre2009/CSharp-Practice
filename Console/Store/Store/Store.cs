namespace Store;

class Store : IDisposable
{
    public string Name { get; }
    public string Address { get; }
    public string Type { get; }
    public string Food { get; }
    public string Household { get; }
    public string Shoes { get; }

    private bool disposed = false;

    public Store(string name, string address, string type, string food, string household, string shoes)
    {
        Name = name;
        Address = address;
        Type = type;
        Food = food;
        Household = household;
        Shoes = shoes;
    }

    public void Print()
    {
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Address: {Address}");
        Console.WriteLine($"Type: {Type}");
        Console.WriteLine($"Food: {Food}");
        Console.WriteLine($"Household: {Household}");
        Console.WriteLine($"Shoes: {Shoes}");
    }
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!disposed)
        {
            if (disposing)
            {
                Console.WriteLine("Releasing managed resources.");
            }

            disposed = true;
            Console.WriteLine("Store object disposed.");
        }
    }
}
