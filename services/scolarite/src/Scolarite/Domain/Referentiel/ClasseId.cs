namespace Scolarite.Domain.Referentiel;

public readonly record struct ClasseId(Guid Value)
{
    public static ClasseId Nouveau() => new(Guid.CreateVersion7());
}
