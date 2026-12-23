using System;
using AUDIT.Data;
using AUDIT.Models;
using Microsoft.EntityFrameworkCore;

namespace AUDIT;

internal class Program
{
    public static async Task Main(string[] args)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("Data Source=audit.db")
            .Options;

        using var context = new AppDbContext(options);
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();

        var category = new Category { Name = "Electronics" };
        context.Categories.Add(category);
        await context.SaveChangesAsync("admin");

        var product = new Product
        {
            Name = "Laptop",
            Price = 1000,
            Description = "Powerful laptop",
            Category = category
        };
        context.Products.Add(product);
        await context.SaveChangesAsync("user1");

        product.Price = 1200;
        await context.SaveChangesAsync("user2");

        context.Products.Remove(product);
        await context.SaveChangesAsync("user3");

        Console.WriteLine("AUDIT LOGS:");
        foreach (var log in context.AuditLogs.OrderBy(l => l.Id))
        {
            Console.WriteLine($"[{log.ChangedAt}] {log.Action} {log.EntityName} #{log.EntityId} by {log.ChangedBy}");
            Console.WriteLine($"Old: {log.OldValues}");
            Console.WriteLine($"New: {log.NewValues}");
            Console.WriteLine("--------");
        }
    }
}
