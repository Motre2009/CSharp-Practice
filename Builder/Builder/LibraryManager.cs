namespace Builder;

public class LibraryManager
{
    private static readonly LibraryManager _instance = new LibraryManager();
    private readonly List<Book> _books;
    private static readonly object _lock = new object();

    private LibraryManager()
    {
        _books = new List<Book>();
    }

    public static LibraryManager Instance => _instance;

    public void AddBook(Book book)
    {
        if (book == null || string.IsNullOrWhiteSpace(book.Title))
        {
            throw new ArgumentException("Book cannot be null and must have a title.");
        }

        lock (_lock)
        {
            _books.Add(book);
        }
    }

    public List<Book> GetAllBooks()
    {
        lock (_lock)
        {
            return new List<Book>(_books);
        }
    }
}
