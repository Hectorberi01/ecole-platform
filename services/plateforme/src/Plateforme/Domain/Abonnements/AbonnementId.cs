namespace Plateforme.Domain.Abonnements;

public readonly record struct AbonnementId(Guid Value)
{
    public static AbonnementId Nouveau() => new(Guid.CreateVersion7());
}
