using BuildingBlocks.Application.Securite;
using BuildingBlocks.Tenancy;

namespace BuildingBlocks.Testing;

/// <summary>Auteur des requêtes en test : modifiable entre deux envois (rôles, école, système).</summary>
public sealed class UtilisateurDeTest : IUtilisateurCourant, ITenantContext
{
    public Guid? Id { get; set; } = Guid.CreateVersion7();

    public Guid? EcoleId { get; set; }

    public bool EstSysteme { get; set; }

    public IReadOnlyCollection<string> Roles { get; set; } = [];

    /// <summary>Null par défaut : pas de contrôle de portée parent.</summary>
    public IReadOnlyCollection<Guid>? ElevesAccessibles { get; set; }

    Guid? ITenantContext.TenantId => EcoleId;

    /// <summary>Utilisateur connecté avec ces rôles dans l'école.</summary>
    public UtilisateurDeTest Devient(Guid? ecole, params string[] roles)
    {
        EstSysteme = false;
        Id ??= Guid.CreateVersion7();
        EcoleId = ecole;
        Roles = roles;
        return this;
    }

    /// <summary>Handler d'intégration ou tâche planifiée, dans le contexte de l'école.</summary>
    public UtilisateurDeTest DevientSysteme(Guid? ecole)
    {
        EstSysteme = true;
        Id = null;
        EcoleId = ecole;
        Roles = [];
        return this;
    }
}
