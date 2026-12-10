using System.Globalization;
using BuildingBlocks.Domain;

namespace Scolarite.Domain.Eleves;

/// <summary>Matricule unique dans l'école : ELV-{année}-{numéro sur 5 chiffres}.</summary>
public sealed class Matricule : ValueObject
{
    private Matricule(string value) => Value = value;

    public string Value { get; }

    /// <summary>Le numéro vient de la séquence de l'école : un numéro nul ou négatif est un bug.</summary>
    public static Matricule Generer(int annee, int numero)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(numero);
        return new Matricule(string.Create(CultureInfo.InvariantCulture, $"ELV-{annee}-{numero:D5}"));
    }

    /// <summary>Relecture depuis la persistance.</summary>
    public static Matricule FromValue(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        return new Matricule(value);
    }

    public override string ToString() => Value;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
