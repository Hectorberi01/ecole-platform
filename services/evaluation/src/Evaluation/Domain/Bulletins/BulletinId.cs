namespace Evaluation.Domain.Bulletins;

public readonly record struct BulletinId(Guid Value)
{
    public static BulletinId Nouveau() => new(Guid.CreateVersion7());
}
