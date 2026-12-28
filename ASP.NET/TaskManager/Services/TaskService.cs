using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using TaskManager.Data;
using TaskManager.Models;

namespace TaskManager.Services;

public class TaskService
{
    private readonly AppDbContext _db;
    private readonly IMemoryCache _cache;
    private readonly ILogger<TaskService> _logger;

    private const string StatsKey = "task:stats";

    public TaskService(AppDbContext db, IMemoryCache cache, ILogger<TaskService> logger)
    {
        _db = db;
        _cache = cache;
        _logger = logger;
    }

    public async Task<(List<TaskItem> Items, int Total)> GetPagedAsync(
        string? search, TaskItemStatus? status, int? categoryId,
        int page, int pageSize, CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Max(1, pageSize);

        var query = _db.Tasks
            .Include(t => t.Category)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(t =>
                t.Title.Contains(search) ||
                (t.Description != null && t.Description.Contains(search)));

        if (status.HasValue)
            query = query.Where(t => t.Status == status.Value);

        if (categoryId.HasValue)
            query = query.Where(t => t.CategoryId == categoryId.Value);

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderByDescending(t => (int)t.Priority)
            .ThenBy(t => t.DueDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public async Task<List<TaskItem>> GetRecentAsync(int count, CancellationToken ct = default)
        => await _db.Tasks
            .Include(t => t.Category)
            .AsNoTracking()
            .OrderByDescending(t => t.CreatedAt)
            .Take(count)
            .ToListAsync(ct);

    public async Task<TaskItem?> GetByIdAsync(int id, CancellationToken ct = default)
        => await _db.Tasks
            .Include(t => t.Category)
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task<TaskItem> CreateAsync(TaskItem task, CancellationToken ct = default)
    {
        _db.Tasks.Add(task);
        await _db.SaveChangesAsync(ct);
        _cache.Remove(StatsKey);
        _logger.LogInformation("Task [{Id}] '{Title}' created", task.Id, task.Title);
        return task;
    }

    public async Task<bool> UpdateAsync(int id, TaskItem updated, CancellationToken ct = default)
    {
        var task = await _db.Tasks.FindAsync([id], ct);
        if (task is null) return false;

        task.Title = updated.Title;
        task.Description = updated.Description;
        task.Priority = updated.Priority;
        task.Status = updated.Status;
        task.DueDate = updated.DueDate;
        task.CategoryId = updated.CategoryId;

        if (updated.Status == TaskItemStatus.Done && task.CompletedAt is null)
            task.CompletedAt = DateTime.UtcNow;
        else if (updated.Status != TaskItemStatus.Done)
            task.CompletedAt = null;

        await _db.SaveChangesAsync(ct);
        _cache.Remove(StatsKey);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var task = await _db.Tasks.FindAsync([id], ct);
        if (task is null) return false;

        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync(ct);
        _cache.Remove(StatsKey);
        return true;
    }

    public record TaskStats(int Total, int InProgress, int Done, int Overdue);

    public async Task<TaskStats> GetStatsAsync(CancellationToken ct = default)
    {
        return await _cache.GetOrCreateAsync(StatsKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
            var all = await _db.Tasks.AsNoTracking().ToListAsync(ct);
            return new TaskStats(
                all.Count,
                all.Count(t => t.Status == TaskItemStatus.InProgress),
                all.Count(t => t.Status == TaskItemStatus.Done),
                all.Count(t => t.IsOverdue));
        }) ?? new TaskStats(0, 0, 0, 0);
    }
}
