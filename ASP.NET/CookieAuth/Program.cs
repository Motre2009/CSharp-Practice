using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text.Encodings.Web;
using CookieAuth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/login";
    options.AccessDeniedPath = "/access-denied";
    options.ExpireTimeSpan = TimeSpan.FromHours(2);
    options.SlidingExpiration = false;
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Admin", policy => policy.RequireRole("Admin"));
});

builder.Services.AddScoped<IClaimsTransformation, CompanyAdminClaimsTransformation>();

var googleClientId = builder.Configuration["Google:ClientId"];
var googleClientSecret = builder.Configuration["Google:ClientSecret"];
var googleConfigured = !string.IsNullOrWhiteSpace(googleClientId)
    && !string.IsNullOrWhiteSpace(googleClientSecret);

if (googleConfigured)
{
    builder.Services.AddAuthentication()
        .AddGoogle(options =>
        {
            options.ClientId = googleClientId!;
            options.ClientSecret = googleClientSecret!;
            options.ClaimActions.MapJsonKey("avatar_url", "picture");
            options.Events.OnRemoteFailure = context =>
            {
                var logger = context.HttpContext.RequestServices
                    .GetRequiredService<ILoggerFactory>()
                    .CreateLogger("CookieAuth.Google");
                var reason = context.Failure?.InnerException?.Message
                    ?? context.Failure?.Message
                    ?? "unknown";
                logger.LogWarning("Google remote authentication failed: {Reason}", reason);
                context.Response.Redirect("/login?error=true");
                context.HandleResponse();
                return Task.CompletedTask;
            };
        });
}

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", () => Results.Redirect("/dashboard"));

app.MapGet("/login", (string? error) =>
{
    var message = error switch
    {
        "true" => "<p class=\"error\">Не вдалося увійти через Google. Спробуйте ще раз.</p>",
        "not-configured" => "<p class=\"error\">Google-вхід не налаштовано. Додайте ClientId і ClientSecret через user-secrets.</p>",
        _ => ""
    };

    return Html("""
        <!DOCTYPE html>
        <html lang="uk">
        <head>
            <meta charset="utf-8">
            <title>Вхід</title>
        </head>
        <body>
            <h1>Вхід</h1>
            <p><a href="/login/google">Увійти через Google</a></p>
        """ + message + """
        </body>
        </html>
        """);
}).AllowAnonymous();

app.MapGet("/login/google", (SignInManager<IdentityUser> signInManager) =>
{
    if (!googleConfigured)
    {
        return Results.Redirect("/login?error=not-configured");
    }

    var properties = signInManager.ConfigureExternalAuthenticationProperties(
        GoogleDefaults.AuthenticationScheme,
        "/signin-google-callback");

    return Results.Challenge(properties, [GoogleDefaults.AuthenticationScheme]);
}).AllowAnonymous();

app.MapGet("/signin-google-callback", async (
    SignInManager<IdentityUser> signInManager,
    UserManager<IdentityUser> userManager,
    ILoggerFactory loggerFactory,
    HttpContext httpContext) =>
{
    var logger = loggerFactory.CreateLogger("GoogleCallback");

    var info = await signInManager.GetExternalLoginInfoAsync();
    if (info == null)
    {
        logger.LogWarning("Google callback failed: external login info is null");
        return Results.Redirect("/login?error=true");
    }

    var email = info.Principal.FindFirstValue(ClaimTypes.Email);
    if (string.IsNullOrWhiteSpace(email))
    {
        logger.LogWarning("Google callback failed: email claim is missing");
        return Results.Redirect("/login?error=true");
    }

    var user = await userManager.FindByLoginAsync(info.LoginProvider, info.ProviderKey);

    if (user == null)
    {
        user = await userManager.FindByEmailAsync(email);

        if (user == null)
        {
            user = new IdentityUser { UserName = email, Email = email };
            var createResult = await userManager.CreateAsync(user);
            if (!createResult.Succeeded)
            {
                logger.LogWarning(
                    "Google callback failed to create user: {Errors}",
                    string.Join("; ", createResult.Errors.Select(error => $"{error.Code}: {error.Description}")));
                return Results.Redirect("/login?error=true");
            }
        }

        var addLoginResult = await userManager.AddLoginAsync(user, info);
        if (!addLoginResult.Succeeded)
        {
            logger.LogWarning(
                "Google callback failed to add external login: {Errors}",
                string.Join("; ", addLoginResult.Errors.Select(error => $"{error.Code}: {error.Description}")));
            return Results.Redirect("/login?error=true");
        }
    }

    var claims = new List<Claim>();
    var avatarUrl = info.Principal.FindFirstValue("avatar_url");
    if (!string.IsNullOrWhiteSpace(avatarUrl))
    {
        claims.Add(new Claim("avatar_url", avatarUrl));
    }

    await signInManager.SignInWithClaimsAsync(user, isPersistent: false, claims);
    await httpContext.SignOutAsync(IdentityConstants.ExternalScheme);
    return Results.Redirect("/dashboard");
}).AllowAnonymous();

app.MapGet("/dashboard", (ClaimsPrincipal user) =>
{
    var name = HtmlEncoder.Default.Encode(user.Identity?.Name ?? "Користувач");
    var roles = user.FindAll(ClaimTypes.Role)
        .Select(claim => claim.Value)
        .Distinct()
        .ToList();
    var rolesHtml = roles.Count == 0
        ? "<li>немає</li>"
        : string.Join("", roles.Select(role => $"<li>{HtmlEncoder.Default.Encode(role)}</li>"));
    var adminLink = roles.Contains("Admin")
        ? "<p><a href=\"/admin\">Адмін-сторінка</a></p>"
        : "";

    return Html($"""
        <!DOCTYPE html>
        <html lang="uk">
        <head>
            <meta charset="utf-8">
            <title>Dashboard</title>
        </head>
        <body>
            <h1>Dashboard</h1>
            <p>Ви увійшли як <strong>{name}</strong>.</p>
            <p>Ролі:</p>
            <ul>{rolesHtml}</ul>
            {adminLink}
        </body>
        </html>
        """);
}).RequireAuthorization();

app.MapGet("/admin", () => Html("""
    <!DOCTYPE html>
    <html lang="uk">
    <head>
        <meta charset="utf-8">
        <title>Адмін-панель</title>
    </head>
    <body>
        <h1>Адмін-панель</h1>
        <p>Доступ дозволено лише користувачам із роллю Admin.</p>
        <p><a href="/dashboard">Повернутися до dashboard</a></p>
    </body>
    </html>
    """)).RequireAuthorization("Admin");

app.MapGet("/access-denied", () => Html("""
    <!DOCTYPE html>
    <html lang="uk">
    <head>
        <meta charset="utf-8">
        <title>Доступ заборонено</title>
    </head>
    <body>
        <h1>Доступ заборонено</h1>
        <p>У вас немає прав для перегляду цієї сторінки.</p>
        <p><a href="/dashboard">Повернутися до dashboard</a></p>
    </body>
    </html>
    """)).AllowAnonymous();

app.MapPost("/register", async (UserManager<IdentityUser> userManager, RegisterDto dto) =>
{
    if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
    {
        return Results.BadRequest("Email і пароль обов'язкові.");
    }

    if (!new EmailAddressAttribute().IsValid(dto.Email))
    {
        return Results.BadRequest("Некоректний формат email.");
    }

    var user = new IdentityUser { UserName = dto.Email, Email = dto.Email };
    var result = await userManager.CreateAsync(user, dto.Password);

    if (result.Succeeded)
    {
        return Results.Ok();
    }

    return Results.BadRequest(result.Errors);
});

app.Run();

static IResult Html(string html) => Results.Content(html, "text/html; charset=utf-8");
