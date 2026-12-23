namespace Backpack;

class Backpack
{
    public string Color;
    public string Brand;
    public string Fabric;
    public double Weight;
    public double Capacity;

    public BackpackItem[] contents = new BackpackItem[10];
    private int itemCount = 0;

    public event Action<BackpackItem> ItemAdded;
    public event Action<BackpackItem> ItemRemoved;
    public event Action<BackpackItem> ItemModified;

    public void FillCharacteristics(string color, string brand, string fabric, double weight, double capacity)
    {
        Color = color;
        Brand = brand;
        Fabric = fabric;
        Weight = weight;
        Capacity = capacity;
    }

    public double GetCurrentVolume()
    {
        double sum = 0;
        for (int i = 0; i < itemCount; i++)
        {
            sum += contents[i].Volume;
        }
        return sum;
    }

    public void AddItem(BackpackItem item)
    {
        if (GetCurrentVolume() + item.Volume > Capacity)
        {
            throw new Exception($"Backpack capacity exceeded when adding {item.Name}");
        }
        contents[itemCount++] = item;
        ItemAdded?.Invoke(item);
    }

    public void RemoveItem(BackpackItem item)
    {
        for (int i = 0; i < itemCount; i++)
        {
            if (contents[i] == item)
            {
                contents[i] = contents[itemCount - 1];
                contents[itemCount - 1] = null;
                itemCount--;
                ItemRemoved?.Invoke(item);
                return;
            }
        }
        Console.WriteLine("Item not found for removal.");
    }

    public void ModifyItem(BackpackItem item, double newWeight, double newVolume)
    {
        for (int i = 0; i < itemCount; i++)
        {
            if (contents[i] == item)
            {
                double newTotalVolume = GetCurrentVolume() - item.Volume + newVolume;
                if (newTotalVolume > Capacity)
                {
                    throw new Exception($"Backpack capacity exceeded when modifying {item.Name}");
                }
                contents[i].Weight = newWeight;
                contents[i].Volume = newVolume;
                ItemModified?.Invoke(item);
                return;
            }
        }
        Console.WriteLine("Item not found for modification.");
    }
}
