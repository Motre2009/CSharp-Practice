namespace Prototype;


internal class Program
{
    static void Main(string[] args)
    {
        Book[] books = new Book[5];
        books[0] = new Book("The Soccer Star", "Sally Morgan", 2009);
        books[1] = new Book("The Adventures of Tom Sawyer", "Mark Twain", 1876);
        books[2] = new Book("Born to Run", "Christopher McDougall", 2009);
        books[3] = new Book("Open", "Andre Agassi", 2009);
        books[4] = new Book("Charlotte’s Web", "E.B. White", 1952);

        Console.WriteLine("Original book:");
        Book original = books[0];
        original.Print();

        Book clone = (Book)original.Clone();
        clone.Title = "The Soccer Star (Special Edition)";
        clone.Year = 2023;

        Console.WriteLine("\nCloned and modified book:");
        clone.Print();

        Console.WriteLine("\nOriginal book (unchanged):");
        original.Print();

        Console.WriteLine("\nIs same object? " + (original == clone));
    }
}
