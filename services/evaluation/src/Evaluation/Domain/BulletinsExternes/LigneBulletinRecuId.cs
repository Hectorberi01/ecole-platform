namespace Evaluation.Domain.BulletinsExternes;

public readonly record struct LigneBulletinRecuId(Guid Value)
{
    public static LigneBulletinRecuId Nouveau() => new(Guid.CreateVersion7());
}
