using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Domain.Abonnements;

/// <summary>Prix annuel de l'abonnement par élève inscrit.</summary>
public sealed class PrixParEleve : ValueObject
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private PrixParEleve()
    {
    }
#pragma warning restore CS8618

    private PrixParEleve(Money montant) => Montant = montant;

    public Money Montant { get; }

    public static Result<PrixParEleve> Depuis(Money montant) =>
        montant.Amount > 0 && montant.Currency == Money.Xof ? new PrixParEleve(montant) : AbonnementsErrors.PrixInvalide;

    public Money Pour(int eleves)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(eleves);
        return new Money(checked(Montant.Amount * eleves), Montant.Currency);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Montant;
    }
}
