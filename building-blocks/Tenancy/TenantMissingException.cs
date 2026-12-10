namespace BuildingBlocks.Tenancy;

/// <summary>Opération multi-tenant sans école résolue : traduite en 400.</summary>
public sealed class TenantMissingException : Exception
{
    public TenantMissingException()
        : base("Aucune école (tenant) n'est résolue pour cette requête.")
    {
    }

    public TenantMissingException(string message)
        : base(message)
    {
    }

    public TenantMissingException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
