namespace Scolarite.Domain.Referentiel;

public readonly record struct AnneeScolaireId(Guid Value)
{
    public static AnneeScolaireId Nouveau() => new(Guid.CreateVersion7());
}
