using System.Globalization;
using BuildingBlocks.Domain;
using Finance.Domain.Caisse;

namespace Finance.Domain.Encaissement;

/// <summary>REC-{poste}-{année}-{séquence sur 6 chiffres} : une série continue par poste, même hors ligne.</summary>
public sealed class NumeroRecu : ValueObject
{
    private NumeroRecu(string valeur) => Valeur = valeur;

    public string Valeur { get; }

    /// <summary>La séquence vient du poste, sans trou : nulle ou négative, c'est un bug.</summary>
    public static NumeroRecu Generer(PosteCaisse poste, int annee, int sequence)
    {
        ArgumentNullException.ThrowIfNull(poste);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sequence);
        return new NumeroRecu(string.Create(CultureInfo.InvariantCulture, $"REC-{poste.Code}-{annee}-{sequence:D6}"));
    }

    public static NumeroRecu FromValue(string valeur)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(valeur);
        return new NumeroRecu(valeur);
    }

    public override string ToString() => Valeur;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valeur;
    }
}
