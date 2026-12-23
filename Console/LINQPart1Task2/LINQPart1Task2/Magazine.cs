namespace LINQPart1Task2;

class Magazine
{
    public string Title { get; set; }
    public string Genre { get; set; }
    public int NumbersOfPages { get; set; }
    public DateTime DateOfRealese { get; set; }

    public Magazine() { }

    public Magazine (string title, string genre, int numbersOfPages)
    {
        Title = title;
        Genre = genre;
        NumbersOfPages = numbersOfPages;
    }
}
