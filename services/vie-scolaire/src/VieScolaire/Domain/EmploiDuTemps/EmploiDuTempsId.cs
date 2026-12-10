namespace VieScolaire.Domain.EmploiDuTemps;

public readonly record struct EmploiDuTempsId(Guid Value)
{
    public static EmploiDuTempsId Nouveau() => new(Guid.CreateVersion7());
}
