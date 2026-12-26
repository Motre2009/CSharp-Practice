using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using NotificationCenter.Data;
using NotificationCenter.Models;
using NotificationCenter.Services;

namespace NotificationCenter;

public record CreateNotificationRequest(int UserId, string Message);

public static class NotificationEndpoints
{
    public static void MapLevel1(WebApplication app)
    {
        app.MapGet("/api/notifications/{userId}/unread", async (AppDbContext db, int userId) =>
        {
            var notifications = await db.Notifications
                .AsNoTracking()
                .Where(n => n.UserId == userId && !n.IsRead)
                .OrderByDescending(n => n.CreatedAt)
                .ThenByDescending(n => n.Id)
                .ToListAsync();

            return Results.Ok(notifications);
        });

        app.MapPost("/api/notifications/{userId}/mark-read", async (AppDbContext db, int userId) =>
        {
            await db.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));

            return Results.Ok();
        });
    }

    public static void MapCreate(WebApplication app)
    {
        app.MapPost("/api/notifications", async Task<IResult> (AppDbContext db, NotificationBroadcaster broadcaster, CreateNotificationRequest request) =>
        {
            if (request.UserId <= 0)
            {
                return Results.BadRequest(new { error = "UserId must be positive." });
            }

            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return Results.BadRequest(new { error = "Message is required." });
            }

            var notification = new Notification
            {
                UserId = request.UserId,
                Message = request.Message,
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            db.Notifications.Add(notification);
            await db.SaveChangesAsync();

            await broadcaster.BroadcastAsync(notification.Message);

            return Results.Created($"/api/notifications/{notification.Id}", notification);
        });
    }

    public static void MapLevel2(WebApplication app)
    {
        app.MapGet("/api/notifications/{userId}/long-poll", async Task<IResult> (AppDbContext db, int userId, CancellationToken ct) =>
        {
            var timeout = TimeSpan.FromSeconds(30);
            var interval = TimeSpan.FromSeconds(2);
            var startedAt = Stopwatch.StartNew();

            try
            {
                while (!ct.IsCancellationRequested)
                {
                    var notifications = await db.Notifications
                        .AsNoTracking()
                        .Where(n => n.UserId == userId && !n.IsRead)
                        .OrderByDescending(n => n.CreatedAt)
                        .ThenByDescending(n => n.Id)
                        .ToListAsync(ct);

                    if (notifications.Count > 0)
                    {
                        return Results.Ok(notifications);
                    }

                    var remaining = timeout - startedAt.Elapsed;
                    if (remaining <= TimeSpan.Zero)
                    {
                        return Results.NoContent();
                    }

                    var delay = remaining < interval ? remaining : interval;
                    await Task.Delay(delay, ct);
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                return Results.NoContent();
            }

            return Results.NoContent();
        });
    }

    public static void MapLevel3(WebApplication app)
    {
        app.MapGet("/api/notifications/stream", async (HttpContext ctx, NotificationBroadcaster broadcaster, CancellationToken ct) =>
        {
            ctx.Response.Headers.Append("Content-Type", "text/event-stream");
            ctx.Response.Headers.Append("Cache-Control", "no-cache");

            try
            {
                await ctx.Response.StartAsync(ct);
                await ctx.Response.Body.FlushAsync(ct);

                await foreach (var msg in broadcaster.SubscribeAsync(ct))
                {
                    var safeMessage = msg.ReplaceLineEndings(" ");
                    await ctx.Response.WriteAsync($"data: {safeMessage}\n\n", ct);
                    await ctx.Response.Body.FlushAsync(ct);
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
            }
        });
    }
}
