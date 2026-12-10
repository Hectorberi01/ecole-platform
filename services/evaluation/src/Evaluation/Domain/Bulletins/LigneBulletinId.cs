namespace Evaluation.Domain.Bulletins;

public readonly record struct LigneBulletinId(Guid Value)
{
    public static LigneBulletinId Nouveau() => new(Guid.CreateVersion7());
}
