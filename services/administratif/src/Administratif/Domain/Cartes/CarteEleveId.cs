namespace Administratif.Domain.Cartes;

public readonly record struct CarteEleveId(Guid Value)
{
    public static CarteEleveId Nouveau() => new(Guid.CreateVersion7());
}
