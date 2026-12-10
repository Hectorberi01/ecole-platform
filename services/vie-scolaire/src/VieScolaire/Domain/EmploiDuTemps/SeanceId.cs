namespace VieScolaire.Domain.EmploiDuTemps;

public readonly record struct SeanceId(Guid Value)
{
    public static SeanceId Nouveau() => new(Guid.CreateVersion7());
}
