using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Domain.Abonnements;

/// <summary>SMS offerts chaque mois par l'abonnement, crédités au portefeuille de l'école.</summary>
public sealed class QuotaSmsInclus : ValueObject
{
    private QuotaSmsInclus(int parMois) => ParMois = parMois;

    public int ParMois { get; }

    public static Result<QuotaSmsInclus> Depuis(int parMois) => parMois >= 0 ? new QuotaSmsInclus(parMois) : AbonnementsErrors.QuotaInvalide;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return ParMois;
    }
}
