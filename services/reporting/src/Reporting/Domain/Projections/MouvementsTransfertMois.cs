using BuildingBlocks.Domain;

namespace Reporting.Domain.Projections;

/// <summary>Entrées (EleveAccueilliParTransfert) et sorties (EleveTransfere) par transfert d'une école sur un mois.</summary>
public sealed class MouvementsTransfertMois : ITenantOwned
{
    private MouvementsTransfertMois(Guid tenantId, int annee, int mois)
    {
        TenantId = tenantId;
        Annee = annee;
        Mois = mois;
    }

    public Guid TenantId { get; private set; }

    public int Annee { get; private set; }

    public int Mois { get; private set; }

    public int Entrees { get; private set; }

    public int Sorties { get; private set; }

    public int Solde => Entrees - Sorties;

    public static MouvementsTransfertMois Ouvrir(EcoleId ecole, int annee, int mois) => new(ecole.Value, annee, mois);

    public void EnregistrerEntree() => Entrees++;

    public void EnregistrerSortie() => Sorties++;
}
