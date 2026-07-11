namespace Backpack;


internal class Program
{
    static void Main()
    {
        Backpack backpack = new Backpack();
        backpack.FillCharacteristics("Black", "Adidas", "Nylon", 1.5, 30.0);

        backpack.ItemAdded += item => Console.WriteLine($"Added: {item.Name}");
        backpack.ItemRemoved += item => Console.WriteLine($"Removed: {item.Name}");
        backpack.ItemModified += item => Console.WriteLine($"Modified: {item.Name}");

        try
        {
            BackpackItem laptop = new BackpackItem("Laptop", 2.0, 10.0);
            BackpackItem book = new BackpackItem("Book", 0.5, 5.0);
            BackpackItem tablet = new BackpackItem("Tablet", 1.0, 8.0);

            backpack.AddItem(laptop);
            backpack.AddItem(book);
            backpack.AddItem(tablet);

            BackpackItem extraBag = new BackpackItem("Briefcase", 1.0, 10.0);
            backpack.AddItem(extraBag);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Exception: " + ex.Message);
        }

        try
        {
            BackpackItem target = null;
            for (int i = 0; i < 10; i++)
            {
                if (backpack.contents[i] != null && backpack.contents[i].Name == "Book")
                {
                    target = backpack.contents[i];
                    break;
                }
            }

            if (target != null)
            {
                backpack.ModifyItem(target, 0.5, 20.0);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Exception: " + ex.Message);
        }

        if (backpack.contents[0] != null)
        {
            backpack.RemoveItem(backpack.contents[0]);
        }

        Console.WriteLine("Program finished.");
    }
}
