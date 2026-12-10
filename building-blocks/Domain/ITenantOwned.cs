namespace BuildingBlocks.Domain;

/// <summary>Donnée appartenant à une école (tenant). Filtrée par EF Core et par la RLS PostgreSQL.</summary>
public interface ITenantOwned
{
    Guid TenantId { get; }
}
