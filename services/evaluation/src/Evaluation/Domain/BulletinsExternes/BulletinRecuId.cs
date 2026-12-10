namespace Evaluation.Domain.BulletinsExternes;

public readonly record struct BulletinRecuId(Guid Value)
{
    public static BulletinRecuId Nouveau() => new(Guid.CreateVersion7());
}
