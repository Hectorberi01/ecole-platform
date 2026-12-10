namespace Scolarite.Domain.Familles;

public readonly record struct TuteurId(Guid Value)
{
    public static TuteurId Nouveau() => new(Guid.CreateVersion7());
}
