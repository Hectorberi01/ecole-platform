namespace Rh.Domain.Temps;

public readonly record struct LigneHeuresId(Guid Value)
{
    public static LigneHeuresId Nouveau() => new(Guid.CreateVersion7());
}
