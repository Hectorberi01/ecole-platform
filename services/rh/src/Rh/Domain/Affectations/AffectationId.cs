namespace Rh.Domain.Affectations;

public readonly record struct AffectationId(Guid Value)
{
    public static AffectationId Nouveau() => new(Guid.CreateVersion7());
}
