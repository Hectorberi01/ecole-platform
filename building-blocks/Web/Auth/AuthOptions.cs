namespace BuildingBlocks.Web.Auth;

public sealed class AuthOptions
{
    public const string SectionName = "Auth";

    /// <summary>Autorité OpenID Connect (service Identité) hors développement.</summary>
    public string? Authority { get; set; }

    public string Issuer { get; set; } = "ecole-identite";

    public string Audience { get; set; } = "ecole-api";

    /// <summary>Clé symétrique de DÉVELOPPEMENT (user-secrets ou paramètre Aspire), au moins 32 caractères.</summary>
    public string? DevSigningKey { get; set; }
}
