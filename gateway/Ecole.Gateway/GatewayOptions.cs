namespace Ecole.Gateway;

public sealed class GatewayOptions
{
    public const string SectionName = "Gateway";

    /// <summary>Slugs des services routés en /api/{slug}/**.</summary>
    public IList<string> Services { get; init; } = [];

    /// <summary>Adresse explicite d'un service (hors Aspire) ; sinon http://{slug} via la découverte de services.</summary>
    public IDictionary<string, string> Destinations { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Domaine de base : {ecole}.{BaseDomain} désigne l'école.</summary>
    public string? BaseDomain { get; init; }

    /// <summary>Correspondance slug d'école -> tenant. Fournie à terme par le service Plateforme.</summary>
    public IDictionary<string, Guid> Tenants { get; init; } = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase);

    /// <summary>Accepte l'en-tête X-Tenant-Id du client (développement uniquement).</summary>
    public bool AcceptTenantHeader { get; init; }

    /// <summary>Origines des clients web (ex. https://app.ecole.bj) ; vide : pas de CORS.</summary>
    public IList<string> OriginesAutorisees { get; init; } = [];

    /// <summary>Derrière un proxy TLS (Traefik) : IP et schéma lus dans X-Forwarded-For / X-Forwarded-Proto. La gateway ne doit alors PAS être exposée directement.</summary>
    public bool DerriereProxy { get; init; }

    public RateLimitOptions RateLimit { get; init; } = new();
}
