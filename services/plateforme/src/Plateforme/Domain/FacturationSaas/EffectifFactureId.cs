namespace Plateforme.Domain.FacturationSaas;

public readonly record struct EffectifFactureId(Guid Value)
{
    public static EffectifFactureId Nouveau() => new(Guid.CreateVersion7());
}
