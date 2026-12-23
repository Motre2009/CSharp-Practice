using GamesProject.Models;

namespace GamesProject.Services;

public class StatisticsService
{
    private readonly GameDbContext _context;

    public StatisticsService(GameDbContext context) => _context = context;

    public void ShowGameTypeCounts()
    {
        int single = _context.Games.Count(g => !g.IsMultiplayer);
        int multi = _context.Games.Count(g => g.IsMultiplayer);
        Console.WriteLine($"Single: {single}, Multi: {multi}");
    }

    public void ShowTopGameByGenre()
    {
        Console.Write("Жанр: ");
        var genre = Console.ReadLine();

        var game = _context.Games
            .Where(g => g.Genre.Name == genre)
            .OrderByDescending(g => g.SoldCopies)
            .FirstOrDefault();

        if (game != null)
            Console.WriteLine($"Top: {game.Title} ({game.SoldCopies})");
        else Console.WriteLine("Немає гри.");
    }

    public void ShowTop5Games()
    {
        Console.Write("Жанр: ");
        var genre = Console.ReadLine();

        var top = _context.Games
            .Where(g => g.Genre.Name == genre)
            .OrderByDescending(g => g.SoldCopies)
            .Take(5).ToList();

        var min = _context.Games
            .Where(g => g.Genre.Name == genre)
            .OrderBy(g => g.SoldCopies)
            .Take(5).ToList();

        Console.WriteLine("🔝 Топ-5:");
        top.ForEach(g => Console.WriteLine($"{g.Title} — {g.SoldCopies}"));

        Console.WriteLine("🔽 Мінімальні 5:");
        min.ForEach(g => Console.WriteLine($"{g.Title} — {g.SoldCopies}"));
    }

    public void ShowFullGameInfo()
    {
        Console.Write("Назва гри: ");
        var title = Console.ReadLine();

        var game = _context.Games
            .Where(g => g.Title == title)
            .Select(g => new
            {
                g.Title,
                Тип = g.IsMultiplayer ? "Multi" : "Single",
                g.SoldCopies,
                Studio = g.Studio.Name,
                City = g.Studio.City.Name,
                Country = g.Studio.City.Country.Name,
                Genre = g.Genre.Name
            }).FirstOrDefault();

        if (game != null)
            Console.WriteLine($"{game.Title}, {game.Тип}, {game.Genre}, Продано: {game.SoldCopies}, Студія: {game.Studio}, {game.City}, {game.Country}");
        else Console.WriteLine("Не знайдено.");
    }

    public void ShowDominantGenrePerStudio()
    {
        var results = _context.Studios
            .Select(s => new
            {
                s.Name,
                TopGenre = s.Games
                    .GroupBy(g => g.Genre.Name)
                    .OrderByDescending(g => g.Count())
                    .Select(g => g.Key)
                    .FirstOrDefault()
            }).ToList();

        foreach (var r in results)
            Console.WriteLine($"{r.Name} — жанр: {r.TopGenre}");
    }
}
