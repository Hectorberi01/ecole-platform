using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Rh.Domain.Contrats;

/// <summary>Rémunération d'une heure de cours d'un vacataire.</summary>
public sealed class TauxHoraire : ValueObject
{
    private TauxHoraire(Money montant) => Montant = montant;

    public Money Montant { get; }

    public static Result<TauxHoraire> Depuis(Money montant) =>
        montant.Amount > 0 && montant.Currency == Money.Xof ? new TauxHoraire(montant) : ContratsErrors.MontantInvalide;

    /// <summary>Arrondi au franc inférieur.</summary>
    public Money Pour(int minutes)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(minutes);
        return new Money(checked(Montant.Amount * minutes) / 60, Montant.Currency);
    }

    public override string ToString() => "***";

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Montant;
    }
}
