namespace Rh.Domain.Temps;

public readonly record struct CongeId(Guid Value)
{
    public static CongeId Nouveau() => new(Guid.CreateVersion7());
}
