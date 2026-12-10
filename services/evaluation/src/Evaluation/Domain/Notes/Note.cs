using System.Globalization;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Domain.Notes;

/// <summary>Note d'un élève sur un barème, au quart de point près.</summary>
public sealed class Note : ValueObject
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Note()
    {
    }
#pragma warning restore CS8618

    private Note(decimal valeur, Bareme bareme)
    {
        Valeur = valeur;
        Bareme = bareme;
    }

    public decimal Valeur { get; }

    public Bareme Bareme { get; }

    /// <summary>Ramenée sur 20 pour les moyennes.</summary>
    public decimal Sur20 => Valeur * 20m / Bareme.Maximum;

    public static Result<Note> Sur(Bareme bareme, decimal valeur)
    {
        ArgumentNullException.ThrowIfNull(bareme);
        return valeur >= 0 && valeur <= bareme.Maximum && valeur * 4 == decimal.Truncate(valeur * 4) ? new Note(valeur, bareme) : NotesErrors.NoteHorsBareme;
    }

    public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"{Valeur}/{Bareme.Maximum}");

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valeur;
        yield return Bareme;
    }
}
