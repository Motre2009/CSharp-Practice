using LiqPayIntegration.Entities;
using Microsoft.EntityFrameworkCore;

namespace LiqPayIntegration.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(order => order.Id);
            entity.Property(order => order.Currency).HasMaxLength(3).IsRequired();
            entity.Property(order => order.Description).HasMaxLength(255).IsRequired();
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(payment => payment.Id);
            entity.Property(payment => payment.Currency).HasMaxLength(3).IsRequired();
            entity.Property(payment => payment.Provider).HasMaxLength(50);
            entity.Property(payment => payment.ProviderTransactionId).HasMaxLength(100);
            entity.Property(payment => payment.IdempotencyKey).HasMaxLength(100).IsRequired();
            entity.HasIndex(payment => payment.IdempotencyKey).IsUnique();
            entity.HasOne(payment => payment.Order)
                .WithMany(order => order.Payments)
                .HasForeignKey(payment => payment.OrderId);
        });
    }
}
