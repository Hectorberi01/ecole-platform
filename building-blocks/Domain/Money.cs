using System.Globalization;

namespace BuildingBlocks.Domain;

/// <summary>Montant en unité mineure entière (le XOF n'a pas de décimale) et devise ISO 4217. JAMAIS de décimal.</summary>
public readonly record struct Money
{
    public const string Xof = "XOF";

    public Money(long amount, string currency)
    {
        if (string.IsNullOrWhiteSpace(currency) || currency.Length != 3)
        {
            throw new DomainException("La devise doit être un code ISO 4217 à 3 lettres.");
        }

        Amount = amount;
        Currency = currency.ToUpperInvariant();
    }

    public long Amount { get; }

    public string Currency { get; }

    public static Money Zero(string currency = Xof) => new(0, currency);

    public static Money FromXof(long amount) => new(amount, Xof);

    public Money Add(Money other)
    {
        EnsureSameCurrency(other);
        return new Money(checked(Amount + other.Amount), Currency);
    }

    public Money Subtract(Money other)
    {
        EnsureSameCurrency(other);
        return new Money(checked(Amount - other.Amount), Currency);
    }

    public bool IsNegative => Amount < 0;

    public static Money operator +(Money left, Money right) => left.Add(right);

    public static Money operator -(Money left, Money right) => left.Subtract(right);

    public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"{Amount} {Currency}");

    private void EnsureSameCurrency(Money other)
    {
        if (!string.Equals(Currency, other.Currency, StringComparison.Ordinal))
        {
            throw new DomainException($"Devises différentes : {Currency} et {other.Currency}.");
        }
    }
}
