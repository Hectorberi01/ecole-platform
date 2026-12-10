namespace Administratif.Domain.Examens;

public readonly record struct CandidatureId(Guid Value)
{
    public static CandidatureId Nouveau() => new(Guid.CreateVersion7());
}
