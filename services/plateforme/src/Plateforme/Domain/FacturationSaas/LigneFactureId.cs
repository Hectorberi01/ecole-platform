namespace Plateforme.Domain.FacturationSaas;

public readonly record struct LigneFactureId(Guid Value)
{
    public static LigneFactureId Nouveau() => new(Guid.CreateVersion7());
}
