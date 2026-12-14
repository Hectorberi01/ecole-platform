using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Finance.Domain.Encaissement;

/// <summary>
/// Réglage d'un opérateur Mobile Money pour une école : ouvert aux parents (application) et/ou à la caisse,
/// taux de frais et qui les paie. Sans réglage enregistré : ouvert partout, sans frais (ParDefaut).
/// </summary>
public sealed class MoyenPaiement : AggregateRoot<MoyenPaiementId>, ITenantOwned
{
    public const decimal TauxMaximal = 10m;

#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private MoyenPaiement()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private MoyenPaiement(MoyenPaiementId id, Guid tenantId, Operateur operateur)
        : base(id)
    {
        TenantId = tenantId;
        Operateur = operateur;
    }

    public Guid TenantId { get; private set; }

    public Operateur Operateur { get; private set; }

    public bool OuvertParents { get; private set; }

    public bool OuvertCaisse { get; private set; }

    /// <summary>En % du montant (0 à 10).</summary>
    public decimal TauxFrais { get; private set; }

    /// <summary>Vrai : frais ajoutés au montant débité au parent ; faux : pris sur l'encaissement de l'école.</summary>
    public bool FraisAuParent { get; private set; }

    public static MoyenPaiement ParDefaut(EcoleId ecole, Operateur operateur) =>
        new(MoyenPaiementId.Nouveau(), ecole.Value, operateur) { OuvertParents = true, OuvertCaisse = true };

    public Result Regler(bool ouvertParents, bool ouvertCaisse, decimal tauxFrais, bool fraisAuParent)
    {
        if (tauxFrais is < 0 or > TauxMaximal || decimal.Round(tauxFrais, 2) != tauxFrais)
        {
            return Result.Failure(EncaissementErrors.TauxFraisInvalide);
        }

        (OuvertParents, OuvertCaisse, TauxFrais, FraisAuParent) = (ouvertParents, ouvertCaisse, tauxFrais, fraisAuParent);
        return Result.Success();
    }

    /// <summary>Frais ajoutés au montant débité au parent, arrondis aux 5 FCFA supérieurs (zéro s'ils sont à la charge de l'école).</summary>
    public Money FraisPayeur(Money montant)
    {
        if (!FraisAuParent || TauxFrais == 0)
        {
            return Money.Zero(montant.Currency);
        }

        var frais = (long)Math.Ceiling(montant.Amount * TauxFrais / 100m / 5m) * 5;
        return new Money(frais, montant.Currency);
    }
}
