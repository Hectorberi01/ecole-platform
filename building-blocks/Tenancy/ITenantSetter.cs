namespace BuildingBlocks.Tenancy;

/// <summary>Positionne le tenant : réservé au middleware et au consommateur Kafka.</summary>
public interface ITenantSetter
{
    void SetTenant(Guid tenantId);
}
