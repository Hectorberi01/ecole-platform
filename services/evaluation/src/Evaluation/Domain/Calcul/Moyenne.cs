using System.Globalization;
using BuildingBlocks.Domain;

namespace Evaluation.Domain.Calcul;

/// <summary>Moyenne sur 20, déjà arrondie selon la règle de l'école.</summary>
public sealed class Moyenne : ValueObject, IComparable<Moyenne>
{
    private Moyenne(decimal valeur) => Valeur = valeur;

    public decimal Valeur { get; }

    public static Moyenne Calculee(decimal brute, RegleArrondi regle)
    {
        ArgumentNullException.ThrowIfNull(regle);
        ArgumentOutOfRangeException.ThrowIfNegative(brute);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(brute, 20m);
        return new Moyenne(regle.Arrondir(brute));
    }

    /// <summary>Relecture (bulletin reçu d'une autre école, persistance).</summary>
    public static Moyenne FromValue(decimal valeur) => new(valeur);

    public int CompareTo(Moyenne? other) => other is null ? 1 : Valeur.CompareTo(other.Valeur);

    public override string ToString() => Valeur.ToString("0.##", CultureInfo.InvariantCulture);

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valeur;
    }
}
