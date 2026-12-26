using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using PostCaching.Data;
using PostCaching.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddMemoryCache();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    if (!db.Posts.Any())
    {
        db.Posts.Add(new Post
        {
            Title = "First post",
            Content = "Initial content",
            UpdatedAt = ToHttpPrecision(DateTime.UtcNow)
        });
        db.SaveChanges();
    }
}

app.MapGet("/posts/{id:int}", (int id, HttpContext context, AppDbContext db, IMemoryCache cache, ILogger<Program> logger) =>
{
    var cacheKey = $"post:{id}";

    if (!cache.TryGetValue(cacheKey, out CachedPost? cachedPost) || cachedPost is null)
    {
        logger.LogInformation("Cache MISS for post {PostId}", id);

        var post = db.Posts.AsNoTracking().FirstOrDefault(p => p.Id == id);
        if (post is null)
        {
            return Results.NotFound();
        }

        cachedPost = new CachedPost(
            post.Id,
            post.Title,
            post.Content,
            DateTime.SpecifyKind(post.UpdatedAt, DateTimeKind.Utc));

        cache.Set(cacheKey, cachedPost);
    }
    else
    {
        logger.LogInformation("Cache HIT for post {PostId}", id);
    }

    context.Response.Headers.LastModified = cachedPost.UpdatedAt.ToString("R");
    context.Response.Headers.CacheControl = "no-cache";

    var ifModifiedSince = context.Request.GetTypedHeaders().IfModifiedSince;
    if (ifModifiedSince.HasValue && cachedPost.UpdatedAt <= ifModifiedSince.Value.UtcDateTime)
    {
        return Results.StatusCode(StatusCodes.Status304NotModified);
    }

    return Results.Ok(cachedPost);
});

app.MapPut("/posts/{id:int}", (int id, UpdatePostRequest request, AppDbContext db, IMemoryCache cache, ILogger<Program> logger) =>
{
    if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Content))
    {
        return Results.BadRequest(new { message = "Title and Content are required." });
    }

    var post = db.Posts.Find(id);
    if (post is null)
    {
        return Results.NotFound();
    }

    var now = ToHttpPrecision(DateTime.UtcNow);
    var previousUpdatedAt = ToHttpPrecision(DateTime.SpecifyKind(post.UpdatedAt, DateTimeKind.Utc));

    post.Title = request.Title;
    post.Content = request.Content;
    post.UpdatedAt = now > previousUpdatedAt ? now : previousUpdatedAt.AddSeconds(1);

    db.SaveChanges();
    cache.Remove($"post:{id}");
    logger.LogInformation("Cache removed for post {PostId}", id);

    return Results.Ok(new CachedPost(post.Id, post.Title, post.Content, post.UpdatedAt));
});

app.Run();

static DateTime ToHttpPrecision(DateTime value)
{
    var utc = value.Kind == DateTimeKind.Utc ? value : value.ToUniversalTime();
    return utc.AddTicks(-(utc.Ticks % TimeSpan.TicksPerSecond));
}

public record CachedPost(int Id, string Title, string Content, DateTime UpdatedAt);

public record UpdatePostRequest(string? Title, string? Content);
