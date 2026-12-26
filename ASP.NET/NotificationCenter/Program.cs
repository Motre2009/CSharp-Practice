using Microsoft.EntityFrameworkCore;
using NotificationCenter;
using NotificationCenter.Data;
using NotificationCenter.Services;

var builder = WebApplication.CreateBuilder(args);

var dbPath = Path.Combine(builder.Environment.ContentRootPath, "notifications.db");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite($"Data Source={dbPath}"));
builder.Services.AddSingleton<NotificationBroadcaster>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.MapGet("/", () => "Hello World!");

NotificationEndpoints.MapLevel1(app);
NotificationEndpoints.MapLevel2(app);
NotificationEndpoints.MapLevel3(app);
NotificationEndpoints.MapCreate(app);

app.Run();
