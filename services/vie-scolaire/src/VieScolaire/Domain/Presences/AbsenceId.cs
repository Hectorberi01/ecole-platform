namespace VieScolaire.Domain.Presences;

public readonly record struct AbsenceId(Guid Value)
{
    public static AbsenceId Nouveau() => new(Guid.CreateVersion7());
}
