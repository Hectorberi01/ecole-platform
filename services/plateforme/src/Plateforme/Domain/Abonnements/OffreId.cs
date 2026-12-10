namespace Plateforme.Domain.Abonnements;

public readonly record struct OffreId(Guid Value)
{
    public static OffreId Nouveau() => new(Guid.CreateVersion7());
}
