using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Rh.Domain.Contrats;

/// <summary>Début et fin (nulle pour un titulaire) du contrat, bornes incluses.</summary>
public sealed class PeriodeContrat : ValueObject
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private PeriodeContrat()
    {
    }
#pragma warning restore CS8618

    private PeriodeContrat(DateOnly debut, DateOnly? fin)
    {
        Debut = debut;
        Fin = fin;
    }

    public DateOnly Debut { get; }

    public DateOnly? Fin { get; }

    public static Result<PeriodeContrat> Depuis(DateOnly debut, DateOnly? fin) =>
        fin is null || fin >= debut ? new PeriodeContrat(debut, fin) : ContratsErrors.PeriodeInvalide;

    public bool Contient(DateOnly date) => date >= Debut && (Fin is null || date <= Fin);

    /// <summary>Jours du contrat compris entre deux dates incluses.</summary>
    public int JoursEntre(DateOnly debut, DateOnly fin)
    {
        var premier = Debut > debut ? Debut : debut;
        var dernier = Fin is { } f && f < fin ? f : fin;
        return Math.Max(0, dernier.DayNumber - premier.DayNumber + 1);
    }

    internal PeriodeContrat TermineeLe(DateOnly fin) => new(Debut, fin);

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Debut;
        yield return Fin;
    }
}
