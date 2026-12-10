using System.Globalization;
using BuildingBlocks.Domain.Results;

namespace BuildingBlocks.Domain;

/// <summary>Pourcentage de 0 à 100, deux décimales au plus (ex. 12,5 % de réduction).</summary>
public sealed class Pourcentage : ValueObject
{
    public static readonly Error HorsLimites = Error.Validation("pourcentage.hors-limites", "Un pourcentage est compris entre 0 et 100, avec deux décimales au plus.");

    private Pourcentage(decimal valeur) => Valeur = valeur;

    public static Pourcentage Zero { get; } = new(0m);

    public static Pourcentage Cent { get; } = new(100m);

    public decimal Valeur { get; }

    public static Result<Pourcentage> Depuis(decimal valeur) =>
        valeur is >= 0m and <= 100m && decimal.Round(valeur, 2) == valeur ? new Pourcentage(valeur) : HorsLimites;

    /// <summary>Part d'un montant, arrondie à l'unité inférieure (un franc n'est jamais inventé).</summary>
    public Money Appliquer(Money montant) =>
        new((long)decimal.Floor(montant.Amount * Valeur / 100m), montant.Currency);

    public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"{Valeur} %");

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valeur;
    }
}
