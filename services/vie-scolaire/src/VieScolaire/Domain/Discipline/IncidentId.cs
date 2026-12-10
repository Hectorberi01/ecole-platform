namespace VieScolaire.Domain.Discipline;

public readonly record struct IncidentId(Guid Value)
{
    public static IncidentId Nouveau() => new(Guid.CreateVersion7());
}
