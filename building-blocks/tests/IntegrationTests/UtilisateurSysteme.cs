using BuildingBlocks.Application.Securite;
using BuildingBlocks.Tenancy;

namespace BuildingBlocks.IntegrationTests;

/// <summary>Auteur d'une tâche planifiée : le système (comme UtilisateurCourant hors requête HTTP).</summary>
public sealed class UtilisateurSysteme(ITenantContext tenant) : IUtilisateurCourant
{
    public Guid? Id => null;

    public Guid? EcoleId => tenant.TenantId;

    public bool EstSysteme => true;

    public IReadOnlyCollection<string> Roles => [];
}
