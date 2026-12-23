namespace Authors_Books;

internal class Program
{
    static void AddAuthor()
    {
        Console.Write("Enter author ID: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Enter author name: ");
        string name = Console.ReadLine();

        var author = new Author(id, name);

        author.Save();

        Console.WriteLine("Author added!");
    }

    static void AddBookToAuthor()
    {
        Console.Write("Enter author ID: ");
        int authorId = int.Parse(Console.ReadLine());

        var authors = Author.LoadAll();

        if (!authors.Any(a => a.Id == authorId))
        {
            Console.WriteLine("Author not found!");
            return;
        }

        Console.Write("Enter book ID: ");
        int bookId = int.Parse(Console.ReadLine());

        Console.Write("Enter book title: ");
        string title = Console.ReadLine();

        var book = new Book(bookId, title, authorId);

        book.Save();

        Console.WriteLine("Book added!");
    }

    static void DeleteAuthor()
    {
        Console.Write("Enter author ID to delete: ");
        int authorId = int.Parse(Console.ReadLine());

        var authors = Author.LoadAll();
        var author = authors.FirstOrDefault(a => a.Id == authorId);

        if (author == null)
        {
            Console.WriteLine("Author not found!");
            return;
        }

        author.Delete();

        Console.WriteLine("Author and all their books deleted!");
    }

    static void ShowAllAuthors()
    {
        var authors = Author.LoadAll();

        if (authors.Count == 0)
        {
            Console.WriteLine("No authors in the database.");
            return;
        }

        Console.WriteLine("\nList of authors:");

        foreach (var author in authors)
        {
            Console.WriteLine($"Author: {author.Name}");
            var books = author.GetBooks();

            foreach (var book in books)
            {
                Console.WriteLine($"  - {book.Title}");
            }
        }
    }

    static void UpdateBookTitle()
    {
        Console.Write("Enter book ID to update: ");
        int bookId = int.Parse(Console.ReadLine());
        var books = Book.LoadAll();
        var book = books.FirstOrDefault(b => b.Id == bookId);

        if (book == null)
        {
            Console.WriteLine("Book not found!");
            return;
        }

        Console.Write("Enter new book title: ");
        string newTitle = Console.ReadLine();

        book.Title = newTitle;
        book.Save();

        Console.WriteLine("Book title updated!");
    }
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("\n--- Menu ---");
            Console.WriteLine("1. Add a new author");
            Console.WriteLine("2. Add a new book to an author");
            Console.WriteLine("3. Delete an author (and all their books)");
            Console.WriteLine("4. Display the list of all authors with their books");
            Console.WriteLine("5. Update a book title");
            Console.WriteLine("6. Exit the program");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddAuthor();
                    break;
                case "2":
                    AddBookToAuthor();
                    break;
                case "3":
                    DeleteAuthor();
                    break;
                case "4":
                    ShowAllAuthors();
                    break;
                case "5":
                    UpdateBookTitle();
                    break;
                case "6":
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }
}

