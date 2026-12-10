namespace BuildingBlocks.Application.Abstractions;

/// <summary>Tenant des événements qui ne concernent aucune école (comptes, sessions).</summary>
public static class TenantEvenement
{
    public static readonly Guid Plateforme = Guid.Empty;
}
