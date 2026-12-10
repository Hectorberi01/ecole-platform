using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Domain.Abonnements;

/// <summary>Période couverte par l'abonnement, bornes incluses, 12 mois au plus.</summary>
public sealed class PeriodeAbonnement : ValueObject
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private PeriodeAbonnement()
    {
    }
#pragma warning restore CS8618

    private PeriodeAbonnement(DateOnly debut, DateOnly fin)
    {
        Debut = debut;
        Fin = fin;
    }

    public DateOnly Debut { get; }

    public DateOnly Fin { get; }

    public static Result<PeriodeAbonnement> Depuis(DateOnly debut, DateOnly fin) =>
        fin > debut && fin < debut.AddYears(1) ? new PeriodeAbonnement(debut, fin) : AbonnementsErrors.PeriodeInvalide;

    /// <summary>Un an à partir du début.</summary>
    public static PeriodeAbonnement UnAn(DateOnly debut) => new(debut, debut.AddYears(1).AddDays(-1));

    public bool Contient(DateOnly date) => date >= Debut && date <= Fin;

    public PeriodeAbonnement Suivante() => UnAn(Fin.AddDays(1));

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Debut;
        yield return Fin;
    }
}
