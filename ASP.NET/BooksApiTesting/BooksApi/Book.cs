namespace BooksApi;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
}

public class BookRequest
{
    public string? Title { get; set; }
    public string? Author { get; set; }
}
