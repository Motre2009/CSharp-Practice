using System.Linq;

namespace LINQPart1Task2;

internal class Program
{
    static void Main(string[] args)
    {
        var magazine = new List<Magazine>
        {
            new Magazine { Title = "Field & Stream", Genre = "Hunting, Fishing, Outdoors", NumbersOfPages = 120, DateOfRealese = new DateTime(2022, 12, 1) },
            new Magazine { Title = "Vogue", Genre = "Fashion", NumbersOfPages = 150, DateOfRealese = new DateTime(2022, 9, 1) },
            new Magazine { Title = "Popular Mechanics", Genre = "Science, Engineering, Technology", NumbersOfPages = 100, DateOfRealese = new DateTime(2023, 1, 1) },
            new Magazine { Title = "Sports Illustrated", Genre = "Sports", NumbersOfPages = 120, DateOfRealese = new DateTime(2022, 11, 1) },
            new Magazine { Title = "National Geographic", Genre = "Science, Nature", NumbersOfPages = 130, DateOfRealese = new DateTime(2023, 2, 1) },
            new Magazine { Title = "Time", Genre = "News, Politics", NumbersOfPages = 110, DateOfRealese = new DateTime(2023, 3, 1) },
            new Magazine { Title = "Cosmopolitan", Genre = "Lifestyle, Women", NumbersOfPages = 140, DateOfRealese = new DateTime(2023, 4, 1) },
            new Magazine { Title = "Wired", Genre = "Technology, Culture", NumbersOfPages = 100, DateOfRealese = new DateTime(2023, 5, 1) },
            new Magazine { Title = "The Economist", Genre = "Economics, Politics", NumbersOfPages = 150, DateOfRealese = new DateTime(2023, 6, 1) },
            new Magazine { Title = "Auto Entertainment Weekly", Genre = "Movies, TV, Celebrity", NumbersOfPages = 120, DateOfRealese = new DateTime(2023, 7, 1) }
        };


        var moreThanThirtyCharacters = magazine
            .All(m => m.NumbersOfPages > 30);

        var allGenresMatch = magazine
            .All(m => m.Genre == "Politics" || m.Genre == "Fashion" || m.Genre == "Sport");

        var anyGenresMatch = magazine
           .Any(m => m.Genre == "City" || m.Genre == "Garden" || m.Genre == "Fishing");

        var anyHunting = magazine
            .Select(m => m.Genre)
            .Contains("Hunting");

        var firstYearOfRealese = magazine
            .FirstOrDefault(m => m.DateOfRealese.Year == 2022);

        var lastMagazine = magazine
            .LastOrDefault(m => m.Title.StartsWith("Auto"));

        Console.WriteLine($"All magazines have more than 30 pages? {moreThanThirtyCharacters}");
        Console.WriteLine($"All magazines have the genre Politics, Fashion or Sports? {allGenresMatch}");
        Console.WriteLine($"There is at least one magazine in the Garden, Home and Fishing genre? {anyGenresMatch}");
        Console.WriteLine($"Are there any Hunting magazines in the array? {anyHunting}");
        Console.WriteLine($"First magazine with release year 2022: {firstYearOfRealese?.Title}");
        Console.WriteLine($"The last magazine whose name begins with the word Auto: {lastMagazine?.Title}");
    }
}
