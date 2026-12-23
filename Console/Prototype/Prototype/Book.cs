namespace Prototype;

class Book : ICloneable
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }

    public Book (string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }

    public object Clone()
    {
        return new Book(Title, Author, Year);
    }

    public void Print()
    {
        Console.WriteLine("Title: " + Title + ", Author: " + Author + ", Year: " + Year);
    }
}
