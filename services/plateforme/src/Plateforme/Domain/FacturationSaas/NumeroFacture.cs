using System.Globalization;
using BuildingBlocks.Domain;

namespace Plateforme.Domain.FacturationSaas;

/// <summary>Numéro continu par année : FAC-{année}-{séquence sur 5 chiffres}.</summary>
public sealed class NumeroFacture : ValueObject
{
    private NumeroFacture(string valeur) => Valeur = valeur;

    public string Valeur { get; }

    /// <summary>La séquence vient de l'infrastructure, sans trou : une valeur nulle ou négative est un bug.</summary>
    public static NumeroFacture Generer(int annee, int sequence)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sequence);
        return new NumeroFacture(string.Create(CultureInfo.InvariantCulture, $"FAC-{annee}-{sequence:D5}"));
    }

    public static NumeroFacture FromValue(string valeur)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(valeur);
        return new NumeroFacture(valeur);
    }

    public override string ToString() => Valeur;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valeur;
    }
}
