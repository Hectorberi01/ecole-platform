using BuildingBlocks.Domain;

namespace Finance.Domain.Facturation;

/// <summary>Montant restant à payer, jamais négatif.</summary>
public sealed class TotalDu : ValueObject
{
    private TotalDu(Money montant) => Montant = montant;

    public Money Montant { get; }

    public bool EstSolde => Montant.Amount == 0;

    public static TotalDu De(Money montant)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(montant.Amount);
        return new TotalDu(montant);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Montant;
    }
}
