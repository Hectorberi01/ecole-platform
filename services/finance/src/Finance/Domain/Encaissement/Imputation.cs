using BuildingBlocks.Domain;
using Finance.Domain.Facturation;

namespace Finance.Domain.Encaissement;

/// <summary>Part d'un paiement affectée à une échéance.</summary>
public sealed class Imputation : Entity<ImputationId>
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Imputation()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private Imputation(ImputationId id, EcheanceId echeance, Money montant)
        : base(id)
    {
        Echeance = echeance;
        Montant = montant;
    }

    public EcheanceId Echeance { get; private set; }

    public Money Montant { get; private set; }

    internal static Imputation Creer(EcheanceId echeance, Money montant) => new(ImputationId.Nouveau(), echeance, montant);
}
