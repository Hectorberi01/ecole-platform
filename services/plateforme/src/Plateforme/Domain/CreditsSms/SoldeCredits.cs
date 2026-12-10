using BuildingBlocks.Domain;

namespace Plateforme.Domain.CreditsSms;

/// <summary>Nombre de crédits disponibles ; un SMS de plusieurs segments consomme un crédit par segment.</summary>
public sealed class SoldeCredits : ValueObject
{
    private SoldeCredits(int valeur) => Valeur = valeur;

    public static SoldeCredits Zero { get; } = new(0);

    public int Valeur { get; }

    public SoldeCredits Plus(int credits) => new(checked(Valeur + credits));

    /// <summary>Le domaine vérifie le solde avant : un résultat négatif est un bug.</summary>
    public SoldeCredits Moins(int credits)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(credits, Valeur);
        return new(Valeur - credits);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valeur;
    }
}
