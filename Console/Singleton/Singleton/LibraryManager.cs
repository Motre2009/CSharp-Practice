namespace Singleton;

public class LibraryManager
{
    private static readonly LibraryManager _instance = new LibraryManager();
    private readonly List<string> _books;
    private static readonly object _lock = new object();

    private LibraryManager()
    {
        _books = new List<string>();
    }

    public static LibraryManager Instance
    {
        get
        {
            return _instance;
        }
    }

    public void AddBook(string bookName)
    {
        if (string.IsNullOrWhiteSpace(bookName))
        {
            throw new ArgumentException("Book name cannot be empty.");
        }

        lock (_lock)
        {
            if (!_books.Contains(bookName))
            {
                _books.Add(bookName);
            }
        }
    }

    public List<string> GetAllBooks()
    {
        lock (_lock)
        {
            return new List<string>(_books);
        }
    }
}