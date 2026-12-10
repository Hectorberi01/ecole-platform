namespace Plateforme.Domain.FacturationSaas;

public readonly record struct AvoirId(Guid Value)
{
    public static AvoirId Nouveau() => new(Guid.CreateVersion7());
}
