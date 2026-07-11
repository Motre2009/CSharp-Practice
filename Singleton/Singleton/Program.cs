namespace Singleton;

internal class Program
{
    static void AddBook()
    {
        Console.Write("Enter book name: ");
        string name = Console.ReadLine();

        try
        {
            LibraryManager.Instance.AddBook(name);
            Console.WriteLine("Book added!");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static void ShowAllBooks()
    {
        var books = LibraryManager.Instance.GetAllBooks();

        if (books.Count == 0)
        {
            Console.WriteLine("No books in the database.");
            return;
        }

        Console.WriteLine("\nList of books:");
        foreach (var book in books)
        {
            Console.WriteLine($"Book: {book}");
        }
    }

    static void Main(string[] args)
    {
        LibraryManager.Instance.AddBook("The Soccer Star");
        LibraryManager.Instance.AddBook("The Adventures of Tom Sawyer");
        LibraryManager.Instance.AddBook("Charlotte’s Web");
        LibraryManager.Instance.AddBook("Open");
        LibraryManager.Instance.AddBook("Born to Run");

        while (true)
        {
            Console.WriteLine("\n1. Add book");
            Console.WriteLine("2. Show all books");
            Console.WriteLine("3. Exit");
            Console.Write("Choose option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddBook();
                    break;
                case "2":
                    ShowAllBooks();
                    break;
                case "3":
                    return;
                default:
                    Console.WriteLine("Invalid option!");
                    break;
            }
        }
    }
}