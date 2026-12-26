using Microsoft.EntityFrameworkCore;
using PushNotifications.Models;

namespace PushNotifications.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<PushSubscription> PushSubscriptions => Set<PushSubscription>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(user => user.Id);
            entity.Property(user => user.Name).IsRequired().HasMaxLength(100);
            entity.Property(user => user.Email).IsRequired().HasMaxLength(254);
            entity.HasIndex(user => user.Email).IsUnique();
        });

        modelBuilder.Entity<PushSubscription>(entity =>
        {
            entity.HasKey(subscription => subscription.Id);
            entity.Property(subscription => subscription.Endpoint).IsRequired().HasMaxLength(2048);
            entity.Property(subscription => subscription.P256dh).IsRequired().HasMaxLength(200);
            entity.Property(subscription => subscription.Auth).IsRequired().HasMaxLength(100);
            entity.HasIndex(subscription => subscription.Endpoint).IsUnique();
            entity.HasOne(subscription => subscription.User)
                .WithMany(user => user.PushSubscriptions)
                .HasForeignKey(subscription => subscription.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
