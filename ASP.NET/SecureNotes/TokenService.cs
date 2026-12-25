using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace SecureNotes;

public sealed class TokenService
{
    private readonly JwtOptions _options;
    private readonly InMemoryStore _store;
    private readonly SigningCredentials _signingCredentials;
    private readonly JwtSecurityTokenHandler _tokenHandler = new();

    public TokenService(JwtOptions options, InMemoryStore store)
    {
        _options = options;
        _store = store;

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SecretKey));
        _signingCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
    }

    public TokenResponse IssueTokens(UserAccount user, DateTime nowUtc)
    {
        var accessTokenExpiresAt = nowUtc.AddMinutes(_options.AccessTokenMinutes);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim("name", user.Username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(
                JwtRegisteredClaimNames.Iat,
                EpochTime.GetIntDate(nowUtc).ToString(CultureInfo.InvariantCulture),
                ClaimValueTypes.Integer64)
        };

        var jwt = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: nowUtc,
            expires: accessTokenExpiresAt,
            signingCredentials: _signingCredentials);

        var accessToken = _tokenHandler.WriteToken(jwt);
        var refreshToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
        var refreshTokenExpiresAt = nowUtc.AddDays(_options.RefreshTokenDays);

        _store.AddRefreshSession(HashToken(refreshToken), user.Id, refreshTokenExpiresAt, nowUtc);

        return new TokenResponse(accessToken, refreshToken, "Bearer", accessTokenExpiresAt);
    }

    public TokenResponse? Refresh(string refreshToken, DateTime nowUtc)
    {
        var session = _store.ConsumeRefreshSession(HashToken(refreshToken), nowUtc);
        if (session is null)
        {
            return null;
        }

        var user = _store.FindUserById(session.UserId);
        return user is null ? null : IssueTokens(user, nowUtc);
    }

    private static string HashToken(string token)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(hash);
    }
}
