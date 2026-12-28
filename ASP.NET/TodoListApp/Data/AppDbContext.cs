using Microsoft.EntityFrameworkCore;
using TodoListApp.Models;

namespace TodoListApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<TodoItem> TodoItems => Set<TodoItem>();

    public static void Seed(AppDbContext db)
    {
        if (db.TodoItems.Any())
        {
            return;
        }

        var now = DateTime.UtcNow;

        db.TodoItems.AddRange(
            new TodoItem
            {
                Title = "Підготувати план домашнього завдання",
                IsCompleted = true,
                CreatedAt = now.AddHours(-5)
            },
            new TodoItem
            {
                Title = "Реалізувати ViewComponent для списку задач",
                IsCompleted = false,
                CreatedAt = now.AddHours(-3)
            },
            new TodoItem
            {
                Title = "Перевірити CRUD операції",
                IsCompleted = false,
                CreatedAt = now.AddHours(-1)
            });

        db.SaveChanges();
    }
}
