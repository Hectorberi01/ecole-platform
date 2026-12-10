using BuildingBlocks.Domain;

namespace Reporting.Domain.Projections;

/// <summary>Effectif d'une classe et ses mouvements : nouveaux, réinscrits, arrivées et départs par transfert.</summary>
public sealed class EffectifClasse : ITenantOwned
{
    private EffectifClasse(Guid tenantId, Guid classe)
    {
        TenantId = tenantId;
        Classe = classe;
    }

    public Guid TenantId { get; private set; }

    public Guid Classe { get; private set; }

    public int Effectif { get; private set; }

    public int Nouveaux { get; private set; }

    public int Reinscrits { get; private set; }

    public int ArrivesParTransfert { get; private set; }

    public int PartisParTransfert { get; private set; }

    public static EffectifClasse Ouvrir(EcoleId ecole, Guid classe) => new(ecole.Value, classe);

    /// <summary>EleveInscrit (nouveau ou par transfert).</summary>
    public void Inscrire(bool parTransfert)
    {
        Effectif++;
        if (parTransfert)
        {
            ArrivesParTransfert++;
        }
        else
        {
            Nouveaux++;
        }
    }

    /// <summary>EleveReinscrit.</summary>
    public void Reinscrire()
    {
        Effectif++;
        Reinscrits++;
    }

    /// <summary>InscriptionTransferee (départ en cours d'année) ou InscriptionAnnulee d'une inscription validée.</summary>
    public void Retirer(bool parTransfert)
    {
        Effectif = Math.Max(0, Effectif - 1);
        if (parTransfert)
        {
            PartisParTransfert++;
        }
    }

    /// <summary>EleveChangeDeClasse : sortie de l'ancienne classe ou entrée dans la nouvelle, sans changer les compteurs d'inscription.</summary>
    public void Deplacer(bool entree) => Effectif = Math.Max(0, Effectif + (entree ? 1 : -1));
}
