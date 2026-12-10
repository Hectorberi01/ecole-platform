namespace Administratif.Domain.Examens;

public readonly record struct ResultatId(Guid Value)
{
    public static ResultatId Nouveau() => new(Guid.CreateVersion7());
}
