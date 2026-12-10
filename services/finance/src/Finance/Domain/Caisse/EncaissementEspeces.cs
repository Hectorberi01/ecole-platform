using BuildingBlocks.Domain;

namespace Finance.Domain.Caisse;

/// <summary>Espèces reçues pendant la session pour un paiement ; un reçu annulé dans la session sort du total attendu.</summary>
public sealed class EncaissementEspeces : Entity<EncaissementEspecesId>
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private EncaissementEspeces()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private EncaissementEspeces(EncaissementEspecesId id, Guid paiement, Money montant, string numeroRecu)
        : base(id)
    {
        Paiement = paiement;
        Montant = montant;
        NumeroRecu = numeroRecu;
    }

    /// <summary>PaiementId (sous-domaine Encaissement).</summary>
    public Guid Paiement { get; private set; }

    public Money Montant { get; private set; }

    public string NumeroRecu { get; private set; }

    public bool EstAnnule { get; private set; }

    internal static EncaissementEspeces Creer(Guid paiement, Money montant, string numeroRecu) =>
        new(EncaissementEspecesId.Nouveau(), paiement, montant, numeroRecu);

    internal void Annuler() => EstAnnule = true;
}
