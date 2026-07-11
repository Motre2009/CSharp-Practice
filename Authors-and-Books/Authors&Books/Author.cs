namespace Authors_Books;

class Author
{
    public int Id { get; set; }
    public string Name { get; set; }
    private static string authorFile = "authors.txt";

    public Author() { }

    public Author(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public void Save()
    {
        var authors = LoadAll();
        var existing = authors.FirstOrDefault(a => a.Id == this.Id);

        if (existing == null)
        {
            authors.Add(this);
        }
        else
        {
            existing.Name = this.Name;
        }

        File.WriteAllLines(authorFile, authors.Select(a => a.Serialize()));
    }

    public void Delete()
    {
        var authors = LoadAll().Where(a => a.Id != this.Id).ToList();
        File.WriteAllLines(authorFile, authors.Select(a => a.Serialize()));

        var books = Book.LoadAll().Where(b => b.AuthorId != this.Id).ToList();
        File.WriteAllLines(Book.bookFile, books.Select(b => b.Serialize()));
    }

    public static List<Author> LoadAll()
    {
        if (!File.Exists(authorFile))
            return new List<Author>();

        return File.ReadAllLines(authorFile)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(line => Deserialize(line)).ToList();
    }

    public List<Book> GetBooks()
    {
        return Book.LoadAll().Where(b => b.AuthorId == this.Id).ToList();
    }

    private string Serialize()
    {
        return $"{Id}|{Name}";
    }

    private static Author Deserialize(string data)
    {
        var parts = data.Split('|');

        if (parts.Length != 2)
            throw new FormatException("Invalid author data format");

        return new Author
        {
            Id = int.Parse(parts[0]),
            Name = parts[1]
        };
    }
}
