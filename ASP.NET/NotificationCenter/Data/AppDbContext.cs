using Microsoft.EntityFrameworkCore;
using NotificationCenter.Models;

namespace NotificationCenter.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Notification> Notifications => Set<Notification>();
}
