using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace VieScolaire.Domain.EmploiDuTemps;

/// <summary>Heure de début et de fin d'un cours (fin exclue : 8 h-9 h et 9 h-10 h ne se chevauchent pas).</summary>
public sealed class CreneauHoraire : ValueObject
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private CreneauHoraire()
    {
    }
#pragma warning restore CS8618

    private CreneauHoraire(TimeOnly debut, TimeOnly fin)
    {
        Debut = debut;
        Fin = fin;
    }

    public TimeOnly Debut { get; }

    public TimeOnly Fin { get; }

    public int DureeMinutes => (int)(Fin - Debut).TotalMinutes;

    public static Result<CreneauHoraire> Depuis(TimeOnly debut, TimeOnly fin)
    {
        var duree = fin - debut;
        var valide = fin > debut && duree >= TimeSpan.FromMinutes(15) && duree <= TimeSpan.FromHours(4) && debut >= new TimeOnly(6, 0) && fin <= new TimeOnly(20, 0);
        return valide ? new CreneauHoraire(debut, fin) : EmploiDuTempsErrors.CreneauInvalide;
    }

    public bool Chevauche(CreneauHoraire autre)
    {
        ArgumentNullException.ThrowIfNull(autre);
        return Debut < autre.Fin && autre.Debut < Fin;
    }

    public override string ToString() => $"{Debut:HH\\:mm}-{Fin:HH\\:mm}";

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Debut;
        yield return Fin;
    }
}
