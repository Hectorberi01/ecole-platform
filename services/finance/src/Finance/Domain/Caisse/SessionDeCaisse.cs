using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Finance.Domain.Caisse;

/// <summary>Journée d'un caissier sur un poste (FI-05) : fond initial + espèces encaissées = attendu ; la clôture calcule l'écart.</summary>
public sealed class SessionDeCaisse : AggregateRoot<SessionDeCaisseId>, ITenantOwned
{
    private readonly List<EncaissementEspeces> _encaissements = [];

#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private SessionDeCaisse()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private SessionDeCaisse(SessionDeCaisseId id, Guid tenantId, PosteCaisse poste, Guid caissier, Money fondInitial, DateTimeOffset ouverteLe)
        : base(id)
    {
        TenantId = tenantId;
        Poste = poste;
        Caissier = caissier;
        FondInitial = fondInitial;
        OuverteLe = ouverteLe;
        Statut = StatutSessionCaisse.Ouverte;
    }

    public Guid TenantId { get; private set; }

    public PosteCaisse Poste { get; private set; }

    /// <summary>Utilisateur (rôle intendant).</summary>
    public Guid Caissier { get; private set; }

    public Money FondInitial { get; private set; }

    public StatutSessionCaisse Statut { get; private set; }

    public DateTimeOffset OuverteLe { get; private set; }

    public DateTimeOffset? ClotureeLe { get; private set; }

    public Money? MontantCompte { get; private set; }

    public Ecart? Ecart { get; private set; }

    public IReadOnlyCollection<EncaissementEspeces> Encaissements => _encaissements.AsReadOnly();

    public Money Attendu => _encaissements.Where(e => !e.EstAnnule).Aggregate(FondInitial, (total, e) => total + e.Montant);

    /// <summary>posteDejaOuvert : une autre session est ouverte sur le même poste.</summary>
    public static Result<SessionDeCaisse> Ouvrir(EcoleId ecole, PosteCaisse poste, Guid caissier, Money fondInitial, bool posteDejaOuvert, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(poste);
        ArgumentNullException.ThrowIfNull(temps);
        if (posteDejaOuvert)
        {
            return CaisseErrors.PosteDejaOuvert;
        }

        if (fondInitial.Amount < 0 || fondInitial.Currency != Money.Xof)
        {
            return CaisseErrors.FondInvalide;
        }

        var session = new SessionDeCaisse(SessionDeCaisseId.Nouveau(), ecole.Value, poste, caissier, fondInitial, temps.GetUtcNow());
        session.Raise(new CaisseOuverte(session.Id, poste.Code, caissier, fondInitial, session.OuverteLe));
        return session;
    }

    public Result EnregistrerEncaissement(Guid paiement, Money montant, string numeroRecu)
    {
        if (Statut != StatutSessionCaisse.Ouverte)
        {
            return Result.Failure(CaisseErrors.SessionCloturee);
        }

        if (montant.Amount <= 0 || montant.Currency != Money.Xof || string.IsNullOrWhiteSpace(numeroRecu) || _encaissements.Any(e => e.Paiement == paiement))
        {
            return Result.Failure(CaisseErrors.EncaissementInvalide);
        }

        _encaissements.Add(EncaissementEspeces.Creer(paiement, montant, numeroRecu));
        return Result.Success();
    }

    /// <summary>Reçu annulé pendant la session : l'espèce rendue sort de l'attendu ; la ligne reste visible.</summary>
    public Result AnnulerEncaissement(Guid paiement)
    {
        if (Statut != StatutSessionCaisse.Ouverte)
        {
            return Result.Failure(CaisseErrors.SessionCloturee);
        }

        var encaissement = _encaissements.SingleOrDefault(e => e.Paiement == paiement && !e.EstAnnule);
        if (encaissement is null)
        {
            return Result.Failure(CaisseErrors.EncaissementIntrouvable);
        }

        encaissement.Annuler();
        return Result.Success();
    }

    public Result Cloturer(Money montantCompte, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutSessionCaisse.Ouverte)
        {
            return Result.Failure(CaisseErrors.SessionCloturee);
        }

        if (montantCompte.Amount < 0 || montantCompte.Currency != Money.Xof)
        {
            return Result.Failure(CaisseErrors.MontantCompteInvalide);
        }

        var attendu = Attendu;
        Statut = StatutSessionCaisse.Cloturee;
        ClotureeLe = temps.GetUtcNow();
        MontantCompte = montantCompte;
        Ecart = Ecart.Entre(montantCompte, attendu);
        Raise(new CaisseCloturee(Id, Poste.Code, attendu, montantCompte, Ecart.Montant, ClotureeLe.Value));
        return Result.Success();
    }
}
