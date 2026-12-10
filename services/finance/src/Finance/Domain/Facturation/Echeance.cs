using BuildingBlocks.Domain;
using Finance.Domain.Tarification;

namespace Finance.Domain.Facturation;

/// <summary>Tranche d'un frais à payer avant sa date limite ; partiellement payée tant que MontantPaye est inférieur au montant.</summary>
public sealed class Echeance : Entity<EcheanceId>
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Echeance()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private Echeance(EcheanceId id, int numero, TypeFrais type, string libelle, Money montant, DateOnly dateLimite)
        : base(id)
    {
        Numero = numero;
        Type = type;
        Libelle = libelle;
        Montant = montant;
        DateLimite = dateLimite;
        MontantPaye = Money.Zero(montant.Currency);
        Statut = StatutEcheance.AVenir;
    }

    public int Numero { get; private set; }

    public TypeFrais Type { get; private set; }

    public string Libelle { get; private set; }

    public Money Montant { get; private set; }

    public DateOnly DateLimite { get; private set; }

    public Money MontantPaye { get; private set; }

    public StatutEcheance Statut { get; private set; }

    public Money Reste => Montant - MontantPaye;

    public bool EstOuverte => Statut is StatutEcheance.AVenir or StatutEcheance.EnRetard;

    internal static Echeance Creer(int numero, TypeFrais type, string libelle, Money montant, DateOnly dateLimite) =>
        new(EcheanceId.Nouveau(), numero, type, libelle, montant, dateLimite);

    internal void Imputer(Money montant)
    {
        MontantPaye += montant;
        if (Reste.Amount == 0)
        {
            Statut = StatutEcheance.Payee;
        }
    }

    /// <summary>Annulation d'un reçu : l'échéance redevient ouverte, en retard si sa date est passée.</summary>
    internal void Retirer(Money montant, DateOnly aujourdHui)
    {
        MontantPaye -= montant;
        Statut = DateLimite < aujourdHui ? StatutEcheance.EnRetard : StatutEcheance.AVenir;
    }

    internal void PasserEnRetard() => Statut = StatutEcheance.EnRetard;

    /// <summary>Réduction accordée après coup : le montant baisse, jamais sous le déjà payé.</summary>
    internal void Reduire(Money montant)
    {
        Montant -= montant;
        if (Reste.Amount == 0)
        {
            Statut = StatutEcheance.Payee;
        }
    }

    /// <summary>Ce qui a déjà été payé reste acquis : le montant dû est ramené au payé.</summary>
    internal Money Annuler()
    {
        var annule = Reste;
        Montant = MontantPaye;
        Statut = StatutEcheance.Annulee;
        return annule;
    }
}
