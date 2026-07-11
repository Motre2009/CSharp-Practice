using GamesProject.Models;

namespace GamesProject.Services;

public class StudioService
{
    private readonly GameDbContext _context;

    public StudioService(GameDbContext context) => _context = context;

    public void AddStudio()
    {
        Console.Write("Назва студії: ");
        var name = Console.ReadLine();
        Console.Write("ID міста: ");
        int cityId = int.Parse(Console.ReadLine());

        if (!_context.Studios.Any(s => s.Name == name))
        {
            _context.Studios.Add(new Studio { Name = name, CityId = cityId });
            _context.SaveChanges();
            Console.WriteLine("Студію додано.");
        }
        else Console.WriteLine("Така студія вже існує.");
    }

    public void EditStudio()
    {
        Console.Write("Назва студії: ");
        var name = Console.ReadLine();
        var studio = _context.Studios.FirstOrDefault(s => s.Name == name);
        if (studio == null)
        {
            Console.WriteLine("Не знайдено.");
            return;
        }

        Console.Write("Нова назва: ");
        studio.Name = Console.ReadLine();
        _context.SaveChanges();
        Console.WriteLine("Оновлено.");
    }

    public void DeleteStudio()
    {
        Console.Write("Назва студії: ");
        var name = Console.ReadLine();
        var studio = _context.Studios.FirstOrDefault(s => s.Name == name);
        if (studio == null)
        {
            Console.WriteLine("Не знайдено.");
            return;
        }

        Console.Write("Ви впевнені? (y/n): ");
        if (Console.ReadLine()?.ToLower() == "y")
        {
            _context.Studios.Remove(studio);
            _context.SaveChanges();
            Console.WriteLine("Видалено.");
        }
    }
}
