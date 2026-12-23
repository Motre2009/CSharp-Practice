namespace Builder;

internal class Program
{
    static void Main(string[] args)
    {
        LibraryManager library = LibraryManager.Instance;

        Book book1 = new BookBuilder("The Soccer Star")
            .SetAuthor("Sally Morgan")
            .SetYear(2009)
            .SetISBN("123-4567890123")
            .SetPublisher("Sports Press")
            .Build();

        Book book2 = new BookBuilder("Charlotte’s Web")
            .SetAuthor("E.B. White")
            .SetYear(1952)
            .Build();

        library.AddBook(book1);
        library.AddBook(book2);

        Book originalBook = book1;
        Book clonedBook = (Book)originalBook.Clone();
        clonedBook.Title = "The Soccer Star (Special Edition)";
        clonedBook.Year = 2023;

        library.AddBook(new Book("The Adventures of Tom Sawyer", "Mark Twain", 1876));
        library.AddBook(new Book("Open", "Andre Agassi", 2009));
        library.AddBook(new Book("Born to Run", "Christopher McDougall", 2009));

        Console.WriteLine("=== Library Books ===");
        foreach (var book in library.GetAllBooks())
        {
            Console.WriteLine(book);
        }

        Console.WriteLine("\n=== Prototype Demonstration ===");
        Console.WriteLine("Original book: " + originalBook);
        Console.WriteLine("Cloned book: " + clonedBook);
        Console.WriteLine("Is same object? " + (originalBook == clonedBook));

        LibraryManager anotherInstance = LibraryManager.Instance;
        Console.WriteLine("\n=== Singleton Verification ===");
        Console.WriteLine("Is same instance? " + (library == anotherInstance));
    }
}
