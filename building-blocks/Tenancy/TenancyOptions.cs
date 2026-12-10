namespace BuildingBlocks.Tenancy;

public sealed class TenancyOptions
{
    public const string SectionName = "Tenancy";

    public const string TenantClaim = "tenant_id";

    public const string TenantHeader = "X-Tenant-Id";

    /// <summary>Accepte l'en-tête X-Tenant-Id (vrai en développement et derrière la gateway, qui le réécrit).</summary>
    public bool AcceptHeader { get; set; }
}
