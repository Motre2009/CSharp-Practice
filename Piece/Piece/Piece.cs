namespace Piece;

class Piece 
{
    public string NameOfPiece { get; }
    public string AuthorFullName { get; }
    public string Genre { get; }
    public int YearOfRelease { get; }

    public Piece(string nameOfPiece, string authorFullName, string genre, int yearOfRelease)
    {
        NameOfPiece = nameOfPiece;
        AuthorFullName = authorFullName;
        Genre = genre;
        YearOfRelease = yearOfRelease;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Name: {NameOfPiece}, Author: {AuthorFullName}, Genre: {Genre}, Year: {YearOfRelease}");
    }

    ~Piece()
    {
        Console.WriteLine($"Destructor called for: {NameOfPiece}");
    }
}
