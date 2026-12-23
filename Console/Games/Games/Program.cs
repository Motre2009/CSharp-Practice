using System;
using Microsoft.EntityFrameworkCore;
using GamesProject.Services;
using GamesProject.Models;

internal class Program
{
    static void Main(string[] args)
    {
        using var context = new GameDbContext();
        var service = new GameService(context);

        while (true)
        {
            Console.WriteLine("=== Меню ===");
            Console.WriteLine("1. Додати студію");
            Console.WriteLine("2. Змінити студію");
            Console.WriteLine("3. Видалити студію");
            Console.WriteLine("4. Додати гру");
            Console.WriteLine("5. Змінити гру");
            Console.WriteLine("6. Видалити гру");
            Console.WriteLine("7. Кількість однокористувацьких ігор");
            Console.WriteLine("8. Кількість багатокористувацьких ігор");
            Console.WriteLine("9. Найпопулярніша гра за жанром");
            Console.WriteLine("10. Топ-5 ігор за жанром (найбільше продажів)");
            Console.WriteLine("11. Топ-5 ігор за жанром (найменше продажів)");
            Console.WriteLine("12. Повна інформація про гру");
            Console.WriteLine("13. Студії та їх популярні жанри");
            Console.WriteLine("14. Вихід");
            Console.Write("Оберіть опцію: ");
            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    Console.Write("Назва студії: ");
                    string name = Console.ReadLine();
                    Console.Write("ID міста: ");
                    int cityId = int.Parse(Console.ReadLine());
                    service.AddStudio(name, cityId);
                    break;
                case "2":
                    Console.Write("ID студії: ");
                    int updateId = int.Parse(Console.ReadLine());
                    Console.Write("Нова назва студії: ");
                    string newName = Console.ReadLine();
                    service.UpdateStudio(updateId, newName);
                    break;
                case "3":
                    Console.Write("Назва студії для видалення: ");
                    string deleteName = Console.ReadLine();
                    service.DeleteStudio(deleteName);
                    break;
                case "4":
                    Console.Write("Назва гри: ");
                    string title = Console.ReadLine();
                    Console.Write("Чи багатокористувацька (true/false): ");
                    bool isMultiplayer = bool.Parse(Console.ReadLine());
                    Console.Write("Кількість продажів: ");
                    int sold = int.Parse(Console.ReadLine());
                    Console.Write("ID студії: ");
                    int studioId = int.Parse(Console.ReadLine());
                    Console.Write("ID жанру: ");
                    int genreId = int.Parse(Console.ReadLine());
                    service.AddGame(title, isMultiplayer, sold, studioId, genreId);
                    break;
                case "5":
                    Console.Write("ID гри: ");
                    int gameId = int.Parse(Console.ReadLine());
                    Console.Write("Нова назва гри: ");
                    string newTitle = Console.ReadLine();
                    Console.Write("Нові продажі: ");
                    int newSold = int.Parse(Console.ReadLine());
                    service.UpdateGame(gameId, newTitle, newSold);
                    break;
                case "6":
                    Console.Write("Назва гри для видалення: ");
                    string gameName = Console.ReadLine();
                    service.DeleteGameByName(gameName);
                    break;
                case "7":
                    Console.WriteLine("Однокористувацьких ігор: " + service.CountSingleplayerGames());
                    break;
                case "8":
                    Console.WriteLine("Багатокористувацьких ігор: " + service.CountMultiplayerGames());
                    break;
                case "9":
                    Console.Write("Жанр: ");
                    string genre1 = Console.ReadLine();
                    service.ShowTopGameByGenre(genre1);
                    break;
                case "10":
                    Console.Write("Жанр: ");
                    string genre2 = Console.ReadLine();
                    service.ShowTop5GamesByGenre(genre2);
                    break;
                case "11":
                    Console.Write("Жанр: ");
                    string genre3 = Console.ReadLine();
                    service.ShowBottom5GamesByGenre(genre3);
                    break;
                case "12":
                    Console.Write("Назва гри: ");
                    string fullName = Console.ReadLine();
                    service.ShowFullGameInfo(fullName);
                    break;
                case "13":
                    service.ShowStudiosWithPopularGenres();
                    break;
                case "14":
                    return;
                default:
                    Console.WriteLine("Невідома команда.");
                    break;
            }

            Console.WriteLine("\nНатисніть Enter для продовження...");
            Console.ReadLine();
            Console.Clear();
        }
    }
}