using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Routing;
using Microsoft.IdentityModel.Tokens;
using SecureNotes;

var builder = WebApplication.CreateBuilder(args);

var jwtOptions = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()
    ?? throw new InvalidOperationException("Jwt configuration section is missing.");

if (string.IsNullOrWhiteSpace(jwtOptions.Issuer))
{
    throw new InvalidOperationException("Jwt:Issuer is required.");
}

if (string.IsNullOrWhiteSpace(jwtOptions.Audience))
{
    throw new InvalidOperationException("Jwt:Audience is required.");
}

if (Encoding.UTF8.GetByteCount(jwtOptions.SecretKey) < 32)
{
    throw new InvalidOperationException("Jwt:SecretKey must be at least 32 bytes.");
}

if (jwtOptions.AccessTokenMinutes <= 0 || jwtOptions.RefreshTokenDays <= 0)
{
    throw new InvalidOperationException("JWT token lifetimes must be greater than zero.");
}

builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);
builder.Services.AddSingleton(jwtOptions);
builder.Services.AddSingleton<InMemoryStore>();
builder.Services.AddSingleton<TokenService>();
builder.Services.AddSingleton<IPasswordHasher<UserAccount>, PasswordHasher<UserAccount>>();

var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,
            ClockSkew = TimeSpan.Zero,
            ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 }
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapPost("/login", Login);
app.MapPost("/refresh", Refresh);

var notes = app.MapGroup("/notes").RequireAuthorization();
notes.MapPost("", CreateNote);
notes.MapGet("", GetNotes);
notes.MapGet("/{id:long}", GetNote);
notes.MapPut("/{id:long}", UpdateNote);
notes.MapDelete("/{id:long}", DeleteNote);

app.Run();

static IResult Login(
    LoginRequest request,
    InMemoryStore store,
    IPasswordHasher<UserAccount> passwordHasher,
    TokenService tokenService)
{
    if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrEmpty(request.Password))
    {
        return Results.BadRequest(new { message = "Username and password are required." });
    }

    var user = store.FindUser(request.Username.Trim());
    if (user is null)
    {
        return Results.Unauthorized();
    }

    var verificationResult = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
    if (verificationResult == PasswordVerificationResult.Failed)
    {
        return Results.Unauthorized();
    }

    return Results.Ok(tokenService.IssueTokens(user, DateTime.UtcNow));
}

static IResult Refresh(RefreshRequest request, TokenService tokenService)
{
    if (string.IsNullOrWhiteSpace(request.RefreshToken))
    {
        return Results.BadRequest(new { message = "Refresh token is required." });
    }

    var tokens = tokenService.Refresh(request.RefreshToken, DateTime.UtcNow);
    return tokens is null ? Results.Unauthorized() : Results.Ok(tokens);
}

static IResult CreateNote(NoteRequest request, ClaimsPrincipal user, InMemoryStore store)
{
    var userId = GetUserId(user);
    if (userId is null)
    {
        return Results.Unauthorized();
    }

    var error = ValidateNote(request, out var title, out var content);
    if (error is not null)
    {
        return Results.BadRequest(new { message = error });
    }

    var note = store.CreateNote(userId, title, content, DateTime.UtcNow);
    return Results.Created($"/notes/{note.Id}", ToResponse(note));
}

static IResult GetNotes(ClaimsPrincipal user, InMemoryStore store)
{
    var userId = GetUserId(user);
    if (userId is null)
    {
        return Results.Unauthorized();
    }

    var notes = store.GetNotes(userId).Select(ToResponse).ToList();
    return Results.Ok(notes);
}

static IResult GetNote(long id, ClaimsPrincipal user, InMemoryStore store)
{
    var userId = GetUserId(user);
    if (userId is null)
    {
        return Results.Unauthorized();
    }

    var note = store.GetNote(id);
    if (note is null)
    {
        return Results.NotFound();
    }

    return note.OwnerId == userId ? Results.Ok(ToResponse(note)) : Results.Forbid();
}

static IResult UpdateNote(long id, NoteRequest request, ClaimsPrincipal user, InMemoryStore store)
{
    var userId = GetUserId(user);
    if (userId is null)
    {
        return Results.Unauthorized();
    }

    var existing = store.GetNote(id);
    if (existing is null)
    {
        return Results.NotFound();
    }

    if (existing.OwnerId != userId)
    {
        return Results.Forbid();
    }

    var error = ValidateNote(request, out var title, out var content);
    if (error is not null)
    {
        return Results.BadRequest(new { message = error });
    }

    var result = store.UpdateNote(id, userId, title, content, DateTime.UtcNow, out var updatedNote);
    return result switch
    {
        NoteOperationResult.NotFound => Results.NotFound(),
        NoteOperationResult.Forbidden => Results.Forbid(),
        _ => Results.Ok(ToResponse(updatedNote!))
    };
}

static IResult DeleteNote(long id, ClaimsPrincipal user, InMemoryStore store)
{
    var userId = GetUserId(user);
    if (userId is null)
    {
        return Results.Unauthorized();
    }

    return store.DeleteNote(id, userId) switch
    {
        NoteOperationResult.NotFound => Results.NotFound(),
        NoteOperationResult.Forbidden => Results.Forbid(),
        _ => Results.NoContent()
    };
}

static string? GetUserId(ClaimsPrincipal user)
{
    var userId = user.FindFirstValue(JwtRegisteredClaimNames.Sub);
    return string.IsNullOrWhiteSpace(userId) ? null : userId;
}

static string? ValidateNote(NoteRequest request, out string title, out string content)
{
    title = request.Title?.Trim() ?? string.Empty;
    content = request.Content?.Trim() ?? string.Empty;

    if (title.Length == 0)
    {
        return "Title is required.";
    }

    if (title.Length > 200)
    {
        return "Title must be at most 200 characters.";
    }

    if (content.Length == 0)
    {
        return "Content is required.";
    }

    if (content.Length > 20000)
    {
        return "Content must be at most 20000 characters.";
    }

    return null;
}

static NoteResponse ToResponse(Note note)
{
    return new NoteResponse(
        note.Id,
        note.Title,
        note.Content,
        note.OwnerId,
        note.CreatedAt,
        note.UpdatedAt);
}
