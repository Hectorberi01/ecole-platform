namespace BuildingBlocks.Domain;

/// <summary>Donnée appartenant à une école (tenant). Filtrée par EF Core et par la RLS SQL Server.</summary>
public interface ITenantOwned
{
    Guid TenantId { get; }
}
