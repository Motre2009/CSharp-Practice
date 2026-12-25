using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using TwoFactorAuth.Data;

namespace TwoFactorAuth.Services;

public class TokenService
{
    private readonly string _issuer;
    private readonly string _audience;
    private readonly string _tempAudience;
    private readonly SymmetricSecurityKey _key;

    public TokenService(string issuer, string audience, string tempAudience, string key)
    {
        _issuer = issuer;
        _audience = audience;
        _tempAudience = tempAudience;
        _key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
    }

    public string CreateAccessToken(AppUser user)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.UserName ?? string.Empty),
            new Claim("purpose", "auth")
        };

        return WriteToken(claims, _audience, DateTime.UtcNow.AddHours(1));
    }

    public string CreateTempToken(AppUser user)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim("purpose", "2fa")
        };

        return WriteToken(claims, _tempAudience, DateTime.UtcNow.AddMinutes(5));
    }

    public string? ValidateTempToken(string token)
    {
        var handler = new JwtSecurityTokenHandler { MapInboundClaims = false };
        var parameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = _issuer,
            ValidateAudience = true,
            ValidAudience = _tempAudience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = _key,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };

        try
        {
            var principal = handler.ValidateToken(token, parameters, out _);
            if (principal.FindFirstValue("purpose") != "2fa")
            {
                return null;
            }

            return principal.FindFirstValue(JwtRegisteredClaimNames.Sub);
        }
        catch
        {
            return null;
        }
    }

    private string WriteToken(IEnumerable<Claim> claims, string audience, DateTime expires)
    {
        var credentials = new SigningCredentials(_key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: audience,
            claims: claims,
            expires: expires,
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler { MapInboundClaims = false }.WriteToken(token);
    }
}
