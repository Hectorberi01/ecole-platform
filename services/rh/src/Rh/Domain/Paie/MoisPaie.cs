using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Rh.Domain.Paie;

/// <summary>Mois de paie (année, mois de 1 à 12).</summary>
public sealed class MoisPaie : ValueObject
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private MoisPaie()
    {
    }
#pragma warning restore CS8618

    private MoisPaie(int annee, int mois)
    {
        Annee = annee;
        Mois = mois;
    }

    public int Annee { get; }

    public int Mois { get; }

    public DateOnly Premier => new(Annee, Mois, 1);

    public DateOnly Dernier => Premier.AddMonths(1).AddDays(-1);

    public int NombreDeJours => DateTime.DaysInMonth(Annee, Mois);

    public static Result<MoisPaie> Depuis(int annee, int mois) =>
        annee is >= 2000 and <= 2100 && mois is >= 1 and <= 12 ? new MoisPaie(annee, mois) : PaieErrors.MoisInvalide;

    public bool Contient(DateOnly date) => date.Year == Annee && date.Month == Mois;

    public override string ToString() => $"{Annee:D4}-{Mois:D2}";

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Annee;
        yield return Mois;
    }
}
