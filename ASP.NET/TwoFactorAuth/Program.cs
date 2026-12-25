using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QRCoder;
using TwoFactorAuth.Data;
using TwoFactorAuth.Services;

var builder = WebApplication.CreateBuilder(args);

var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrWhiteSpace(jwtKey) || Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException("Jwt:Key is not configured or shorter than 32 bytes. Set it with dotnet user-secrets.");
}

var issuer = builder.Configuration["Jwt:Issuer"] ?? "TwoFactorAuth";
var audience = builder.Configuration["Jwt:Audience"] ?? "TwoFactorAuthApi";
var tempAudience = builder.Configuration["Jwt:TempAudience"] ?? "TwoFactorAuth2FA";
var totpIssuer = builder.Configuration["Totp:Issuer"] ?? "TwoFactorAuth";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services
    .AddIdentityCore<AppUser>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = issuer,
            ValidateAudience = true,
            ValidAudience = audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddSingleton(new TokenService(issuer, audience, tempAudience, jwtKey));
builder.Services.AddSingleton<SmsService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapPost("/register", async (RegisterRequest request, UserManager<AppUser> userManager) =>
{
    var login = request.Login?.Trim();
    var phone = request.Phone?.Trim();

    if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(request.Password) || string.IsNullOrWhiteSpace(phone))
    {
        return Results.BadRequest(new { error = "Логін, пароль і телефон обов'язкові" });
    }

    if (login.Length > 50)
    {
        return Results.BadRequest(new { error = "Логін не може бути довшим за 50 символів" });
    }

    if (!Regex.IsMatch(phone, @"^\+?[0-9]{10,15}$"))
    {
        return Results.BadRequest(new { error = "Телефон має містити від 10 до 15 цифр, можливо з + на початку" });
    }

    var user = new AppUser
    {
        UserName = login,
        PhoneNumber = phone,
        PhoneNumberConfirmed = true
    };

    var result = await userManager.CreateAsync(user, request.Password);
    if (!result.Succeeded)
    {
        return Results.BadRequest(new { errors = result.Errors.Select(e => e.Description) });
    }

    return Results.Created($"/profile", new
    {
        id = user.Id,
        login = user.UserName,
        phone = user.PhoneNumber
    });
});

app.MapPost("/login", async (LoginRequest request, UserManager<AppUser> userManager, TokenService tokens) =>
{
    var login = request.Login?.Trim();
    if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(request.Password))
    {
        return Results.BadRequest(new { error = "Логін і пароль обов'язкові" });
    }

    var user = await userManager.FindByNameAsync(login);
    if (user == null || !await userManager.CheckPasswordAsync(user, request.Password))
    {
        return Results.Json(new { error = "Невірний логін або пароль" }, statusCode: StatusCodes.Status401Unauthorized);
    }

    var tempToken = tokens.CreateTempToken(user);

    return Results.Ok(new
    {
        requiresTwoFactor = true,
        tempToken,
        expiresInSeconds = 300,
        methods = new[] { "sms", "totp" },
        totpConfigured = user.TwoFactorEnabled,
        message = user.TwoFactorEnabled
            ? "Підтвердіть вхід: SMS через POST /2fa/sms або TOTP через POST /2fa/totp/verify"
            : "Підтвердіть вхід: SMS через POST /2fa/sms. Для TOTP спочатку викличте POST /2fa/totp/setup"
    });
});

app.MapPost("/2fa/sms", async (
    SmsRequest request,
    HttpContext httpContext,
    UserManager<AppUser> userManager,
    TokenService tokens,
    SmsService smsService) =>
{
    var (user, error) = await GetTempUser(httpContext, userManager, tokens);
    if (error != null)
    {
        return error;
    }

    if (string.IsNullOrWhiteSpace(request.Code))
    {
        var phone = user!.PhoneNumber;
        if (string.IsNullOrWhiteSpace(phone))
        {
            return Results.BadRequest(new { error = "У користувача не вказано номер телефону" });
        }

        var code = await userManager.GenerateTwoFactorTokenAsync(user, TokenOptions.DefaultPhoneProvider);
        smsService.SendCode(phone, code);

        return Results.Ok(new
        {
            step = "code_sent",
            method = "sms",
            message = "SMS-код згенеровано. У навчальному режимі він записаний у лог сервера."
        });
    }

    var valid = await userManager.VerifyTwoFactorTokenAsync(user!, TokenOptions.DefaultPhoneProvider, request.Code.Trim());
    if (!valid)
    {
        return Results.BadRequest(new { error = "Невірний або прострочений SMS-код" });
    }

    var accessToken = tokens.CreateAccessToken(user!);

    return Results.Ok(new
    {
        token = accessToken,
        tokenType = "Bearer",
        expiresInSeconds = 3600
    });
});

app.MapPost("/2fa/totp/setup", async (
    HttpContext httpContext,
    UserManager<AppUser> userManager,
    TokenService tokens) =>
{
    var (user, error) = await GetTempUser(httpContext, userManager, tokens);
    if (error != null)
    {
        return error;
    }

    var resetResult = await userManager.ResetAuthenticatorKeyAsync(user!);
    if (!resetResult.Succeeded)
    {
        return Results.BadRequest(new { errors = resetResult.Errors.Select(e => e.Description) });
    }

    if (user!.TwoFactorEnabled)
    {
        await userManager.SetTwoFactorEnabledAsync(user, false);
    }

    var key = await userManager.GetAuthenticatorKeyAsync(user);
    if (string.IsNullOrWhiteSpace(key))
    {
        return Results.Problem("Не вдалося згенерувати ключ TOTP", statusCode: StatusCodes.Status500InternalServerError);
    }

    var account = user.UserName ?? user.Id;
    var label = $"{Uri.EscapeDataString(totpIssuer)}:{Uri.EscapeDataString(account)}";
    var authenticatorUri = $"otpauth://totp/{label}?secret={Uri.EscapeDataString(key)}&issuer={Uri.EscapeDataString(totpIssuer)}&digits=6";

    using var qrGenerator = new QRCodeGenerator();
    using var qrData = qrGenerator.CreateQrCode(authenticatorUri, QRCodeGenerator.ECCLevel.Q);
    using var qrCode = new PngByteQRCode(qrData);
    var pngBytes = qrCode.GetGraphic(10);

    return Results.Ok(new
    {
        secret = key,
        authenticatorUri,
        qrCodeBase64 = Convert.ToBase64String(pngBytes),
        qrCodeContentType = "image/png",
        message = "Відскануйте QR-код або введіть ключ вручну, потім підтвердіть код через POST /2fa/totp/verify"
    });
});

app.MapPost("/2fa/totp/verify", async (
    TotpVerifyRequest request,
    HttpContext httpContext,
    UserManager<AppUser> userManager,
    TokenService tokens) =>
{
    var (user, error) = await GetTempUser(httpContext, userManager, tokens);
    if (error != null)
    {
        return error;
    }

    if (string.IsNullOrWhiteSpace(request.Code))
    {
        return Results.BadRequest(new { error = "Код TOTP обов'язковий" });
    }

    var valid = await userManager.VerifyTwoFactorTokenAsync(
        user!,
        TokenOptions.DefaultAuthenticatorProvider,
        request.Code.Trim());

    if (!valid)
    {
        return Results.BadRequest(new { error = "Невірний TOTP-код. Якщо TOTP ще не налаштовано, викличте POST /2fa/totp/setup" });
    }

    if (!user!.TwoFactorEnabled)
    {
        var enableResult = await userManager.SetTwoFactorEnabledAsync(user, true);
        if (!enableResult.Succeeded)
        {
            return Results.BadRequest(new { errors = enableResult.Errors.Select(e => e.Description) });
        }
    }

    var accessToken = tokens.CreateAccessToken(user);

    return Results.Ok(new
    {
        token = accessToken,
        tokenType = "Bearer",
        expiresInSeconds = 3600
    });
});

app.MapGet("/profile", async (ClaimsPrincipal principal, UserManager<AppUser> userManager) =>
{
    if (principal.FindFirstValue("purpose") != "auth")
    {
        return Results.Forbid();
    }

    var userId = principal.FindFirstValue(JwtRegisteredClaimNames.Sub);
    if (string.IsNullOrWhiteSpace(userId))
    {
        return Results.Unauthorized();
    }

    var user = await userManager.FindByIdAsync(userId);
    if (user == null)
    {
        return Results.Unauthorized();
    }

    return Results.Ok(new
    {
        id = user.Id,
        login = user.UserName,
        phone = user.PhoneNumber,
        totpEnabled = user.TwoFactorEnabled
    });
}).RequireAuthorization();

static string? GetBearerToken(HttpContext context)
{
    var header = context.Request.Headers.Authorization.ToString();
    if (!header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
    {
        return null;
    }

    return header["Bearer ".Length..].Trim();
}

static async Task<(AppUser? User, IResult? Error)> GetTempUser(
    HttpContext context,
    UserManager<AppUser> userManager,
    TokenService tokens)
{
    var token = GetBearerToken(context);
    if (string.IsNullOrWhiteSpace(token))
    {
        return (null, Results.Unauthorized());
    }

    var userId = tokens.ValidateTempToken(token);
    if (string.IsNullOrWhiteSpace(userId))
    {
        return (null, Results.Unauthorized());
    }

    var user = await userManager.FindByIdAsync(userId);
    if (user == null)
    {
        return (null, Results.Unauthorized());
    }

    return (user, null);
}

app.Run();

record RegisterRequest(string? Login, string? Password, string? Phone);
record LoginRequest(string? Login, string? Password);
record SmsRequest(string? Code);
record TotpVerifyRequest(string? Code);
