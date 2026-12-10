using BuildingBlocks.Domain;

namespace Reporting.Domain.Projections;

/// <summary>Attendu, payé et reste dû d'un élève, avec sa classe : base des impayés par classe et par famille.</summary>
public sealed class SituationFinanciereEleve : ITenantOwned
{
    private SituationFinanciereEleve(Guid tenantId, Guid eleve)
    {
        TenantId = tenantId;
        Eleve = eleve;
        Attendu = Money.Zero();
        Paye = Money.Zero();
        Annule = Money.Zero();
    }

    public Guid TenantId { get; private set; }

    public Guid Eleve { get; private set; }

    public Guid? Classe { get; private set; }

    /// <summary>Total des échéanciers (EcheancierCree).</summary>
    public Money Attendu { get; private set; }

    public Money Paye { get; private set; }

    /// <summary>Échéances annulées au départ de l'élève (EcheancesAnnulees).</summary>
    public Money Annule { get; private set; }

    /// <summary>Au moins une échéance est passée en retard (EcheanceEnRetard).</summary>
    public bool ARetard { get; private set; }

    public Money ResteDu
    {
        get
        {
            var reste = Attendu - Paye - Annule;
            return reste.IsNegative ? Money.Zero(reste.Currency) : reste;
        }
    }

    public bool EstEnImpaye => ARetard && ResteDu.Amount > 0;

    public static SituationFinanciereEleve Ouvrir(EcoleId ecole, Guid eleve) => new(ecole.Value, eleve);

    public void Classer(Guid classe) => Classe = classe;

    public void Facturer(Money total) => Attendu += total;

    public void Encaisser(Money montant) => Paye += montant;

    public void AnnulerEncaissement(Money montant) => Paye -= montant;

    public void AnnulerEcheances(Money montant) => Annule += montant;

    public void SignalerRetard() => ARetard = true;
}
