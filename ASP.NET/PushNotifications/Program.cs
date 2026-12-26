using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using PushNotifications.Contracts;
using PushNotifications.Data;
using PushNotifications.Models;
using PushNotifications.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=pushnotifications.db";

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));
builder.Services.AddScoped<PushNotificationService>();

if (string.IsNullOrWhiteSpace(builder.Configuration["Vapid:PublicKey"])
    || string.IsNullOrWhiteSpace(builder.Configuration["Vapid:PrivateKey"])
    || string.IsNullOrWhiteSpace(builder.Configuration["Vapid:Subject"]))
{
    throw new InvalidOperationException(
        "VAPID keys are not configured. Set Vapid:PublicKey, Vapid:PrivateKey and Vapid:Subject with dotnet user-secrets.");
}

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
        if (exception is BadHttpRequestException badRequestException)
        {
            context.Response.StatusCode = badRequestException.StatusCode;
            await context.Response.WriteAsJsonAsync(new { error = "Некоректний формат запиту." });
            return;
        }

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await context.Response.WriteAsJsonAsync(new { error = "Внутрішня помилка сервера." });
    });
});

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/vapid-public-key", (IConfiguration configuration) =>
{
    return Results.Ok(new { publicKey = configuration["Vapid:PublicKey"] });
});

app.MapPost("/api/users", async (RegisterUserRequest request, AppDbContext db, ILogger<Program> logger) =>
{
    var errors = RequestValidation.Validate(request);
    if (errors is not null)
    {
        return Results.ValidationProblem(errors);
    }

    var name = request.Name.Trim();
    var email = request.Email.Trim().ToLowerInvariant();

    if (await db.Users.AnyAsync(user => user.Email == email))
    {
        return Results.Conflict(new { error = "Користувач з таким email уже існує." });
    }

    var newUser = new User { Name = name, Email = email };
    db.Users.Add(newUser);

    try
    {
        await db.SaveChangesAsync();
    }
    catch (DbUpdateException exception)
    {
        logger.LogWarning(exception, "Failed to save user {Email}", email);
        return Results.Conflict(new { error = "Користувач з таким email уже існує." });
    }

    logger.LogInformation("Registered user {UserId}", newUser.Id);

    return Results.Created($"/api/users/{newUser.Id}", new
    {
        id = newUser.Id,
        name = newUser.Name,
        email = newUser.Email
    });
});

app.MapPost("/api/push/subscribe", async (
    SubscribeRequest request,
    AppDbContext db,
    ILogger<Program> logger,
    CancellationToken cancellationToken) =>
{
    var errors = RequestValidation.Validate(request);
    if (errors is not null)
    {
        return Results.ValidationProblem(errors);
    }

    var user = await db.Users.FirstOrDefaultAsync(item => item.Id == request.UserId, cancellationToken);
    if (user is null)
    {
        return Results.NotFound(new { error = "Користувача не знайдено." });
    }

    var endpoint = request.Endpoint.Trim();
    var p256dh = request.P256dh.Trim();
    var auth = request.Auth.Trim();

    var subscription = await db.PushSubscriptions.FirstOrDefaultAsync(item => item.Endpoint == endpoint, cancellationToken);
    if (subscription is null)
    {
        subscription = new PushSubscription
        {
            UserId = user.Id,
            Endpoint = endpoint,
            P256dh = p256dh,
            Auth = auth
        };
        db.PushSubscriptions.Add(subscription);
    }
    else
    {
        subscription.UserId = user.Id;
        subscription.P256dh = p256dh;
        subscription.Auth = auth;
    }

    try
    {
        await db.SaveChangesAsync(cancellationToken);
    }
    catch (DbUpdateException exception)
    {
        logger.LogError(exception, "Failed to save push subscription for user {UserId}", user.Id);
        return Results.Conflict(new { error = "Не вдалося зберегти підписку. Спробуйте ще раз." });
    }

    logger.LogInformation(
        "Push subscription {SubscriptionId} saved for user {UserId}",
        subscription.Id,
        user.Id);

    return Results.Ok(new
    {
        message = "Підписку збережено.",
        subscriptionId = subscription.Id,
        userId = user.Id
    });
});

app.MapPost("/api/push/send/{userId:int}", async (
    int userId,
    SendNotificationRequest request,
    AppDbContext db,
    PushNotificationService pushService,
    ILogger<Program> logger,
    CancellationToken cancellationToken) =>
{
    var errors = RequestValidation.Validate(request);
    if (errors is not null)
    {
        return Results.ValidationProblem(errors);
    }

    if (!await db.Users.AnyAsync(user => user.Id == userId, cancellationToken))
    {
        return Results.NotFound(new { error = "Користувача не знайдено." });
    }

    var result = await pushService.SendToUserAsync(
        userId,
        request.Title,
        request.Body,
        request.Url,
        cancellationToken);

    logger.LogInformation(
        "Push send to user {UserId} finished: total {Total}, sent {Sent}, removed {Removed}, failed {Failed}",
        userId,
        result.Total,
        result.Sent,
        result.Removed,
        result.Failed);

    if (result.Total == 0)
    {
        return Results.NotFound(new
        {
            error = "У користувача немає активних підписок.",
            total = result.Total,
            sent = result.Sent,
            removed = result.Removed,
            failed = result.Failed
        });
    }

    return Results.Ok(new
    {
        message = $"Сповіщення надіслано: {result.Sent} із {result.Total} підписок.",
        total = result.Total,
        sent = result.Sent,
        removed = result.Removed,
        failed = result.Failed
    });
});

app.MapPost("/api/push/broadcast", async (
    SendNotificationRequest request,
    PushNotificationService pushService,
    ILogger<Program> logger,
    CancellationToken cancellationToken) =>
{
    var errors = RequestValidation.Validate(request);
    if (errors is not null)
    {
        return Results.ValidationProblem(errors);
    }

    var result = await pushService.BroadcastAsync(
        request.Title,
        request.Body,
        request.Url,
        cancellationToken);

    logger.LogInformation(
        "Broadcast push finished: total {Total}, sent {Sent}, removed {Removed}, failed {Failed}",
        result.Total,
        result.Sent,
        result.Removed,
        result.Failed);

    return Results.Ok(new
    {
        message = result.Total == 0
            ? "Немає активних підписок для відправки."
            : $"Сповіщення надіслано: {result.Sent} із {result.Total} підписок.",
        total = result.Total,
        sent = result.Sent,
        removed = result.Removed,
        failed = result.Failed
    });
});

app.Run();
