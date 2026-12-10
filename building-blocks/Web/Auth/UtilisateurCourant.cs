using System.Security.Cryptography;
using System.Text;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Tenancy;
using Microsoft.AspNetCore.Http;

namespace BuildingBlocks.Web.Auth;

/// <summary>Utilisateur de la requête HTTP (claims sub et role) ; sans requête HTTP (consommateur Kafka, tâche planifiée), c'est le système.</summary>
internal sealed class UtilisateurCourant(IHttpContextAccessor accessor, ITenantContext tenant) : IUtilisateurCourant
{
    public Guid? Id
    {
        get
        {
            var user = accessor.HttpContext?.User;
            var sub = user?.Identity?.IsAuthenticated == true ? user.FindFirst(EcoleClaims.Subject)?.Value : null;
            if (string.IsNullOrWhiteSpace(sub))
            {
                return null;
            }

            // Un sub non-UUID (jeton de développement) donne un identifiant stable.
            return Guid.TryParse(sub, out var id) ? id : new Guid(SHA256.HashData(Encoding.UTF8.GetBytes(sub)).AsSpan(0, 16));
        }
    }

    public Guid? EcoleId => tenant.TenantId;

    public bool EstSysteme => accessor.HttpContext is null;

    public IReadOnlyCollection<Guid>? ElevesAccessibles =>
        accessor.HttpContext?.User.FindAll(EcoleClaims.Eleve).Select(c => Guid.TryParse(c.Value, out var id) ? id : Guid.Empty).Where(id => id != Guid.Empty).ToList() ?? [];

    public IReadOnlyCollection<string> Roles =>
        accessor.HttpContext?.User.FindAll(EcoleClaims.Role).Select(c => c.Value).ToList() ?? [];
}
