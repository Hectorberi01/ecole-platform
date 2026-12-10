namespace VieScolaire.Domain.EmploiDuTemps;

public readonly record struct CreneauId(Guid Value)
{
    public static CreneauId Nouveau() => new(Guid.CreateVersion7());
}
