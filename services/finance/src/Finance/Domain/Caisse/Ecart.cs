using BuildingBlocks.Domain;

namespace Finance.Domain.Caisse;

/// <summary>Compté moins attendu : positif = excédent, négatif = manquant.</summary>
public sealed class Ecart : ValueObject
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Ecart()
    {
    }
#pragma warning restore CS8618

    private Ecart(Money montant) => Montant = montant;

    public Money Montant { get; }

    public bool EstNul => Montant.Amount == 0;

    public bool EstUnManquant => Montant.Amount < 0;

    public static Ecart Entre(Money compte, Money attendu) => new(compte - attendu);

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Montant;
    }
}
