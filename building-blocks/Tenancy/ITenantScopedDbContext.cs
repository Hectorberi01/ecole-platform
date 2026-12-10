namespace BuildingBlocks.Tenancy;

/// <summary>DbContext exposant le tenant courant, lu par le filtre global à chaque requête.</summary>
public interface ITenantScopedDbContext
{
    Guid? CurrentTenantId { get; }
}
