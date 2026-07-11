using System.Reflection;
using System.Text.Json;

namespace Authors_Books;

class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public int AuthorId { get; set; }
    public static string bookFile = "books.txt";

    public Book() { }

    public Book(int id, string title, int authorId)
    {
        Id = id;
        Title = title;
        AuthorId = authorId;
    }

    public void Save()
    {
        var books = LoadAll();
        var existing = books.FirstOrDefault(b => b.Id == this.Id);

        if (existing == null)
        {
            books.Add(this);
        }
        else
        {
            existing.Title = this.Title;
            existing.AuthorId = this.AuthorId;
        }
        File.WriteAllLines(bookFile, books.Select(b => b.Serialize()));
    }

    public void Delete()
    {
        var books = LoadAll().Where(b => b.Id != this.Id).ToList();
        File.WriteAllLines(bookFile, books.Select(b => b.Serialize()));
    }

    public static List<Book> LoadAll()
    {
        if (!File.Exists(bookFile))
            return new List<Book>();

        return File.ReadAllLines(bookFile)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(line => Deserialize(line)).ToList();
    }

    public string Serialize()
    {
        return $"{Id}|{Title}|{AuthorId}";
    }

    private static Book Deserialize(string data)
    {
        var parts = data.Split('|');
        if (parts.Length != 3)
            throw new FormatException("Invalid book data format");
        return new Book
        {
            Id = int.Parse(parts[0]),
            Title = parts[1],
            AuthorId = int.Parse(parts[2])
        };
    }
}
