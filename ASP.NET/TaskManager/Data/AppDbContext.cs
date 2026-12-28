using Microsoft.EntityFrameworkCore;
using TaskManager.Models;

namespace TaskManager.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Робота", Color = "#0d6efd" },
            new Category { Id = 2, Name = "Особисте", Color = "#198754" },
            new Category { Id = 3, Name = "Навчання", Color = "#fd7e14" }
        );

        b.Entity<TaskItem>().HasData(
            new TaskItem
            {
                Id = 1,
                Title = "Вивчити Razor Pages",
                Priority = TaskPriority.High,
                Status = TaskItemStatus.InProgress,
                CategoryId = 3,
                DueDate = DateTime.UtcNow.AddDays(7),
                CreatedAt = DateTime.UtcNow
            }
        );
    }
}
