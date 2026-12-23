using System.Collections.Generic;
using AUDIT.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Reflection.Emit;
using System.Text.Json;
namespace AUDIT.Data;

public class AppDbContext : DbContext
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entities = new[] { typeof(Product), typeof(Category) };

        foreach (var entity in entities)
        {
            modelBuilder.Entity(entity).Property<DateTime?>("CreatedAt");
            modelBuilder.Entity(entity).Property<string>("CreatedBy");
            modelBuilder.Entity(entity).Property<DateTime?>("UpdatedAt");
            modelBuilder.Entity(entity).Property<string>("UpdatedBy");
            modelBuilder.Entity(entity).Property<DateTime?>("DeletedAt");
            modelBuilder.Entity(entity).Property<string>("DeletedBy");

            modelBuilder.Entity(entity).HasQueryFilter(CreateSoftDeleteFilter(entity));
        }
    }

    private static LambdaExpression CreateSoftDeleteFilter(Type entityType)
    {
        var param = Expression.Parameter(entityType, "e");
        var prop = Expression.Call(typeof(EF), "Property", new[] { typeof(DateTime?) }, param, Expression.Constant("DeletedAt"));
        var condition = Expression.Equal(prop, Expression.Constant(null));
        var lambda = Expression.Lambda(condition, param);
        return lambda;
    }

    public override int SaveChanges()
        => SaveChanges("System");

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => SaveChangesAsync("System", cancellationToken);

    public int SaveChanges(string user)
    {
        TrackAudit(user);
        return base.SaveChanges();
    }

    public Task<int> SaveChangesAsync(string user, CancellationToken cancellationToken = default)
    {
        TrackAudit(user);
        return base.SaveChangesAsync(cancellationToken);
    }

    private void TrackAudit(string user)
    {
        var time = DateTime.UtcNow;
        ChangeTracker.DetectChanges();

        foreach (var entry in ChangeTracker.Entries().Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted))
        {
            var entityName = entry.Entity.GetType().Name;
            var entityId = entry.Properties.FirstOrDefault(p => p.Metadata.Name == "Id")?.CurrentValue?.ToString() ?? "";

            if (entry.State == EntityState.Added)
            {
                entry.Property("CreatedAt").CurrentValue = time;
                entry.Property("CreatedBy").CurrentValue = user;
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Property("UpdatedAt").CurrentValue = time;
                entry.Property("UpdatedBy").CurrentValue = user;
            }

            if (entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                entry.Property("DeletedAt").CurrentValue = time;
                entry.Property("DeletedBy").CurrentValue = user;
            }

            var oldValues = new Dictionary<string, object?>();
            var newValues = new Dictionary<string, object?>();

            foreach (var prop in entry.Properties)
            {
                if (prop.IsTemporary || prop.Metadata.IsShadowProperty())
                    continue;

                if (entry.State == EntityState.Modified && prop.IsModified)
                {
                    oldValues[prop.Metadata.Name] = prop.OriginalValue;
                    newValues[prop.Metadata.Name] = prop.CurrentValue;
                }

                if (entry.State == EntityState.Added)
                    newValues[prop.Metadata.Name] = prop.CurrentValue;

                if (entry.State == EntityState.Deleted)
                    oldValues[prop.Metadata.Name] = prop.OriginalValue;
            }

            AuditLogs.Add(new AuditLog
            {
                EntityName = entityName,
                EntityId = entityId,
                Action = entry.State == EntityState.Added ? "Create" :
                         entry.Property("DeletedAt").CurrentValue != null ? "Delete" : "Update",
                ChangedBy = user,
                ChangedAt = time,
                OldValues = oldValues.Count > 0 ? JsonSerializer.Serialize(oldValues) : null,
                NewValues = newValues.Count > 0 ? JsonSerializer.Serialize(newValues) : null
            });
        }
    }
}