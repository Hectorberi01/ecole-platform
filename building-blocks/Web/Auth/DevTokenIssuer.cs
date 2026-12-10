using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace BuildingBlocks.Web.Auth;

/// <summary>Émet des jetons signés avec la clé de développement. JAMAIS en production.</summary>
public sealed class DevTokenIssuer(IOptions<AuthOptions> options, TimeProvider timeProvider)
{
    public string Issue(string subject, string name, Guid tenantId, IEnumerable<string> roles, TimeSpan? lifetime = null, IEnumerable<Guid>? eleves = null)
    {
        var settings = options.Value;
        if (string.IsNullOrWhiteSpace(settings.DevSigningKey))
        {
            throw new InvalidOperationException("Auth:DevSigningKey n'est pas configurée.");
        }

        var claims = new List<Claim>
        {
            new(EcoleClaims.Subject, subject),
            new(EcoleClaims.Name, name),
            new(EcoleClaims.TenantId, tenantId.ToString()),
        };
        claims.AddRange(roles.Select(r => new Claim(EcoleClaims.Role, r)));
        claims.AddRange((eleves ?? []).Select(e => new Claim(EcoleClaims.Eleve, e.ToString())));

        var now = timeProvider.GetUtcNow().UtcDateTime;
        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = settings.Issuer,
            Audience = settings.Audience,
            Subject = new ClaimsIdentity(claims),
            IssuedAt = now,
            NotBefore = now,
            Expires = now.Add(lifetime ?? TimeSpan.FromHours(8)),
            SigningCredentials = new SigningCredentials(CreateKey(settings.DevSigningKey), SecurityAlgorithms.HmacSha256),
        });
    }

    internal static SymmetricSecurityKey CreateKey(string key) => new(Encoding.UTF8.GetBytes(key));
}
