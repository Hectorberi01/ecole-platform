namespace Plateforme.Domain.FacturationSaas;

public readonly record struct FactureSaasId(Guid Value)
{
    public static FactureSaasId Nouveau() => new(Guid.CreateVersion7());
}
