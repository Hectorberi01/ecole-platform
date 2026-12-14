using System.Security.Claims;
using System.Text;
using BuildingBlocks.Domain;
using BuildingBlocks.Web.Auth;
using Identite.Application.Abstractions;
using Identite.Domain.Comptes;
using Identite.Domain.Sessions;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using OpenIddict.Server;

namespace Identite.Infrastructure.Adapters.Securite;

/// <summary>
/// JWT d'accès (15 min) : sub, name, tenant_id, role, sid et un claim eleve par enfant suivi dans l'école (portée parent).
/// Signé par la clé de développement si Auth:DevSigningKey est fournie, sinon par la clé de signature d'OpenIddict (publiée en JWKS).
/// </summary>
internal sealed class EmetteurJetons(IOptions<AuthOptions> auth, IOptionsMonitor<OpenIddictServerOptions> openIddict, TimeProvider temps) : IEmetteurJetons
{
    public static readonly TimeSpan Duree = TimeSpan.FromMinutes(15);

    public JetonAcces Emettre(Utilisateur utilisateur, EcoleId? ecole, IReadOnlyCollection<string> roles, SessionId session)
    {
        ArgumentNullException.ThrowIfNull(utilisateur);
        ArgumentNullException.ThrowIfNull(roles);
        var claims = new List<Claim>
        {
            new(EcoleClaims.Subject, utilisateur.Id.Value.ToString()),
            new(EcoleClaims.Name, utilisateur.Nom.Valeur),
            new("sid", session.Value.ToString()),
        };
        if (ecole is { } tenant)
        {
            claims.Add(new Claim(EcoleClaims.TenantId, tenant.Value.ToString()));
            claims.AddRange(utilisateur.Enfants.Where(e => e.Ecole == tenant).Select(e => new Claim(EcoleClaims.Eleve, e.Eleve.ToString())));
            claims.AddRange(utilisateur.Eleves.Where(e => e.Ecole == tenant).Select(e => new Claim(EcoleClaims.Eleve, e.Eleve.ToString())));
        }

        claims.AddRange(roles.Select(r => new Claim(EcoleClaims.Role, r)));
        var maintenant = temps.GetUtcNow();
        var expire = maintenant + Duree;
        var jeton = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = auth.Value.Issuer,
            Audience = auth.Value.Audience,
            Subject = new ClaimsIdentity(claims),
            IssuedAt = maintenant.UtcDateTime,
            NotBefore = maintenant.UtcDateTime,
            Expires = expire.UtcDateTime,
            SigningCredentials = Signature(),
        });
        return new JetonAcces(jeton, expire);
    }

    private SigningCredentials Signature() =>
        string.IsNullOrWhiteSpace(auth.Value.DevSigningKey)
            ? openIddict.CurrentValue.SigningCredentials.FirstOrDefault() ?? throw new InvalidOperationException("Aucune clé de signature OpenIddict configurée.")
            : new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(auth.Value.DevSigningKey)), SecurityAlgorithms.HmacSha256);
}
