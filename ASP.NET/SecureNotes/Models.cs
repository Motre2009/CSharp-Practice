namespace SecureNotes;

public sealed record UserAccount(string Id, string Username, string PasswordHash);

public sealed record Note(
    long Id,
    string Title,
    string Content,
    string OwnerId,
    DateTime CreatedAt,
    DateTime UpdatedAt);

public enum NoteOperationResult
{
    Success,
    NotFound,
    Forbidden
}

public sealed record RefreshSession(string UserId, DateTime ExpiresAtUtc);

public sealed class JwtOptions
{
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string SecretKey { get; set; } = string.Empty;
    public int AccessTokenMinutes { get; set; }
    public int RefreshTokenDays { get; set; }
}

public sealed record LoginRequest(string? Username, string? Password);

public sealed record RefreshRequest(string? RefreshToken);

public sealed record NoteRequest(string? Title, string? Content);

public sealed record TokenResponse(
    string AccessToken,
    string RefreshToken,
    string TokenType,
    DateTime AccessTokenExpiresAt);

public sealed record NoteResponse(
    long Id,
    string Title,
    string Content,
    string OwnerId,
    DateTime CreatedAt,
    DateTime UpdatedAt);
