namespace Scolarite.Domain.Referentiel;

public readonly record struct PeriodeId(Guid Value)
{
    public static PeriodeId Nouveau() => new(Guid.CreateVersion7());
}
