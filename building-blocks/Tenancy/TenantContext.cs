namespace BuildingBlocks.Tenancy;

internal sealed class TenantContext : ITenantContext, ITenantSetter
{
    public Guid? TenantId { get; private set; }

    public void SetTenant(Guid tenantId)
    {
        if (TenantId.HasValue && TenantId.Value != tenantId)
        {
            throw new InvalidOperationException("Le tenant est déjà fixé pour ce contexte.");
        }

        TenantId = tenantId;
    }
}
