namespace BooksApi;

public class BookStore
{
    private readonly List<Book> _books =
    [
        new Book { Id = 1, Title = "The Hobbit", Author = "J.R.R. Tolkien" },
        new Book { Id = 2, Title = "1984", Author = "George Orwell" },
        new Book { Id = 3, Title = "Clean Code", Author = "Robert C. Martin" }
    ];

    private int _nextId = 4;

    public List<Book> GetAll()
    {
        return _books.ToList();
    }

    public Book? GetById(int id)
    {
        return _books.FirstOrDefault(book => book.Id == id);
    }

    public Book Add(BookRequest request)
    {
        var book = new Book
        {
            Id = _nextId++,
            Title = request.Title!,
            Author = request.Author!
        };

        _books.Add(book);
        return book;
    }

    public bool Update(int id, BookRequest request)
    {
        var book = GetById(id);
        if (book is null)
        {
            return false;
        }

        book.Title = request.Title!;
        book.Author = request.Author!;
        return true;
    }

    public bool Delete(int id)
    {
        var book = GetById(id);
        if (book is null)
        {
            return false;
        }

        return _books.Remove(book);
    }
}
