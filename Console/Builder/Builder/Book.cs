namespace Builder;

public class Book : ICloneable
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }
    public string ISBN { get; set; }
    public string Publisher { get; set; }

    public Book(string title, string author, int year, string isbn = "", string publisher = "")
    {
        Title = title;
        Author = author;
        Year = year;
        ISBN = isbn;
        Publisher = publisher;
    }

    public object Clone()
    {
        return new Book(Title, Author, Year, ISBN, Publisher);
    }

    public override string ToString()
    {
        return $"Title: {Title}, Author: {Author}, Year: {Year}, ISBN: {ISBN}, Publisher: {Publisher}";
    }
}
