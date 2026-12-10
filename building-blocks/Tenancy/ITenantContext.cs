namespace BuildingBlocks.Tenancy;

/// <summary>École (tenant) de la requête ou du message en cours. Null hors contexte d'école.</summary>
public interface ITenantContext
{
    Guid? TenantId { get; }

    bool HasTenant => TenantId.HasValue;

    Guid RequireTenantId() => TenantId ?? throw new TenantMissingException();
}
