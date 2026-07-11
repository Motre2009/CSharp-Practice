using GamesProject.Models;
using Microsoft.EntityFrameworkCore;

namespace GamesProject.Services;

public class GameService
{
    private readonly GameDbContext _context;

    public GameService(GameDbContext context)
    {
        _context = context;
    }

    public void AddStudio(string name, int cityId)
    {
        if (_context.Studios.Any(s => s.Name == name))
        {
            Console.WriteLine("Студія з такою назвою вже існує.");
            return;
        }
        var studio = new Studio { Name = name, CityId = cityId };
        _context.Studios.Add(studio);
        _context.SaveChanges();
        Console.WriteLine("Студія додана.");
    }

    public void UpdateStudio(int id, string newName)
    {
        var studio = _context.Studios.Find(id);
        if (studio == null)
        {
            Console.WriteLine("Студія не знайдена.");
            return;
        }
        studio.Name = newName;
        _context.SaveChanges();
        Console.WriteLine("Студія оновлена.");
    }

    public void DeleteStudio(string name)
    {
        var studio = _context.Studios.FirstOrDefault(s => s.Name == name);
        if (studio == null)
        {
            Console.WriteLine("Студія не знайдена.");
            return;
        }
        Console.WriteLine($"Видалити студію {studio.Name}? (y/n)");
        if (Console.ReadLine()?.ToLower() == "y")
        {
            _context.Studios.Remove(studio);
            _context.SaveChanges();
            Console.WriteLine("Студія видалена.");
        }
    }

    public void AddGame(string title, bool isMultiplayer, int soldCopies, int studioId, int genreId)
    {
        var game = new Game
        {
            Title = title,
            IsMultiplayer = isMultiplayer,
            SoldCopies = soldCopies,
            StudioId = studioId,
            GenreId = genreId
        };
        _context.Games.Add(game);
        _context.SaveChanges();
        Console.WriteLine("Гра додана.");
    }

    public void UpdateGame(int id, string newTitle, int newSoldCopies)
    {
        var game = _context.Games.Find(id);
        if (game == null)
        {
            Console.WriteLine("Гра не знайдена.");
            return;
        }
        game.Title = newTitle;
        game.SoldCopies = newSoldCopies;
        _context.SaveChanges();
        Console.WriteLine("Гра оновлена.");
    }

    public void DeleteGameByName(string title)
    {
        var game = _context.Games.FirstOrDefault(g => g.Title == title);
        if (game == null)
        {
            Console.WriteLine("Гра не знайдена.");
            return;
        }
        _context.Games.Remove(game);
        _context.SaveChanges();
        Console.WriteLine("Гра видалена.");
    }

    public int CountSingleplayerGames()
    {
        return _context.Games.Count(g => !g.IsMultiplayer);
    }

    public int CountMultiplayerGames()
    {
        return _context.Games.Count(g => g.IsMultiplayer);
    }

    public void ShowTopGameByGenre(string genreName)
    {
        var game = _context.Games
            .Include(g => g.Genre)
            .Where(g => g.Genre.Name == genreName)
            .OrderByDescending(g => g.SoldCopies)
            .FirstOrDefault();

        if (game == null)
        {
            Console.WriteLine("Гра не знайдена.");
            return;
        }

        Console.WriteLine($"Найпопулярніша гра у жанрі \"{genreName}\": {game.Title} - Продажі: {game.SoldCopies}");
    }

    public void ShowTop5GamesByGenre(string genreName)
    {
        var games = _context.Games
            .Include(g => g.Genre)
            .Where(g => g.Genre.Name == genreName)
            .OrderByDescending(g => g.SoldCopies)
            .Take(5)
            .ToList();

        Console.WriteLine($"Топ-5 ігор у жанрі \"{genreName}\":");
        foreach (var g in games)
        {
            Console.WriteLine($"{g.Title} - Продажі: {g.SoldCopies}");
        }
    }

    public void ShowBottom5GamesByGenre(string genreName)
    {
        var games = _context.Games
            .Include(g => g.Genre)
            .Where(g => g.Genre.Name == genreName)
            .OrderBy(g => g.SoldCopies)
            .Take(5)
            .ToList();

        Console.WriteLine($"5 ігор з найменшою кількістю продажів у жанрі \"{genreName}\":");
        foreach (var g in games)
        {
            Console.WriteLine($"{g.Title} - Продажі: {g.SoldCopies}");
        }
    }

    public void ShowFullGameInfo(string gameTitle)
    {
        var game = _context.Games
            .Include(g => g.Studio)
                .ThenInclude(s => s.City)
                    .ThenInclude(c => c.Country)
            .Include(g => g.Genre)
            .FirstOrDefault(g => g.Title == gameTitle);

        if (game == null)
        {
            Console.WriteLine("Гра не знайдена.");
            return;
        }

        Console.WriteLine($"Назва гри: {game.Title}");
        Console.WriteLine($"Жанр: {game.Genre.Name}");
        Console.WriteLine($"Студія: {game.Studio.Name}");
        Console.WriteLine($"Місто: {game.Studio.City.Name}");
        Console.WriteLine($"Країна: {game.Studio.City.Country.Name}");
        Console.WriteLine($"Багатокористувацька: {(game.IsMultiplayer ? "Так" : "Ні")}");
        Console.WriteLine($"Продажі: {game.SoldCopies}");
    }

    public void ShowStudiosWithPopularGenres()
    {
        var result = _context.Studios
            .Include(s => s.Games)
            .ThenInclude(g => g.Genre)
            .ToList()
            .Select(s =>
            {
                var topGenre = s.Games
                    .GroupBy(g => g.Genre.Name)
                    .OrderByDescending(gr => gr.Count())
                    .FirstOrDefault();

                return new
                {
                    Studio = s.Name,
                    Genre = topGenre?.Key ?? "Нема жанру",
                    Count = topGenre?.Count() ?? 0
                };
            });

        Console.WriteLine("Студії та жанри, які вони найчастіше створюють:");
        foreach (var item in result)
        {
            Console.WriteLine($"Студія: {item.Studio}, Популярний жанр: {item.Genre}, Кількість ігор: {item.Count}");
        }
    }
}

