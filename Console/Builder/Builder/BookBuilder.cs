namespace Builder;

class BookBuilder
{
    private string _title;
    private string _author;
    private int _year;
    private string _isbn;
    private string _publisher;

    public BookBuilder(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required.");
        _title = title;
        _author = "";
        _year = DateTime.Now.Year;
        _isbn = "";
        _publisher = "";
    }

    public BookBuilder SetAuthor(string author)
    {
        _author = author;
        return this;
    }

    public BookBuilder SetYear(int year)
    {
        _year = year;
        return this;
    }

    public BookBuilder SetISBN(string isbn)
    {
        _isbn = isbn;
        return this;
    }

    public BookBuilder SetPublisher(string publisher)
    {
        _publisher = publisher;
        return this;
    }

    public Book Build()
    {
        return new Book(_title, _author, _year, _isbn, _publisher);
    }
}
