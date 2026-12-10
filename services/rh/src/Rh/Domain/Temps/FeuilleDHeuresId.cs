namespace Rh.Domain.Temps;

public readonly record struct FeuilleDHeuresId(Guid Value)
{
    public static FeuilleDHeuresId Nouveau() => new(Guid.CreateVersion7());
}
