namespace Rh.Domain.Paie;

public readonly record struct BulletinDePaieId(Guid Value)
{
    public static BulletinDePaieId Nouveau() => new(Guid.CreateVersion7());
}
