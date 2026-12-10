using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Domain.CreditsSms;

/// <summary>Sous ce solde, l'école est prévenue qu'il faut racheter des crédits.</summary>
public sealed class SeuilAlerte : ValueObject
{
    private SeuilAlerte(int valeur) => Valeur = valeur;

    public static SeuilAlerte ParDefaut { get; } = new(100);

    public int Valeur { get; }

    public static Result<SeuilAlerte> Depuis(int valeur) => valeur >= 0 ? new SeuilAlerte(valeur) : CreditsSmsErrors.SeuilInvalide;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Valeur;
    }
}
