namespace VieScolaire.Domain.Discipline;

public readonly record struct SanctionId(Guid Value)
{
    public static SanctionId Nouveau() => new(Guid.CreateVersion7());
}
