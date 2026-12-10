using BuildingBlocks.Domain;

namespace Reporting.Domain.Projections;

/// <summary>Encaissé d'une école pour un jour, alimenté par PaiementRecu et RecuAnnule (contre-écriture le jour de l'annulation).</summary>
public sealed class EncaissementsParJour : ITenantOwned
{
    private EncaissementsParJour(Guid tenantId, DateOnly jour)
    {
        TenantId = tenantId;
        Jour = jour;
        Encaisse = Money.Zero();
        Annule = Money.Zero();
    }

    public Guid TenantId { get; private set; }

    public DateOnly Jour { get; private set; }

    public Money Encaisse { get; private set; }

    public Money Annule { get; private set; }

    public int Paiements { get; private set; }

    public Money Net => Encaisse - Annule;

    public static EncaissementsParJour Ouvrir(EcoleId ecole, DateOnly jour) => new(ecole.Value, jour);

    public void EnregistrerPaiement(Money montant)
    {
        Encaisse += montant;
        Paiements++;
    }

    public void EnregistrerAnnulation(Money montant) => Annule += montant;
}
