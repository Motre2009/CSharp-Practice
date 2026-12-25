using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

namespace CookieAuth;

public class CompanyAdminClaimsTransformation : IClaimsTransformation
{
    public Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        var clone = principal.Clone();
        var newIdentity = (ClaimsIdentity)clone.Identity!;
        var email = principal.FindFirstValue(ClaimTypes.Email);

        if (email != null
            && email.EndsWith("@mycompany.com", StringComparison.OrdinalIgnoreCase)
            && !newIdentity.HasClaim(ClaimTypes.Role, "Admin"))
        {
            newIdentity.AddClaim(new Claim(ClaimTypes.Role, "Admin"));
        }

        return Task.FromResult(clone);
    }
}
