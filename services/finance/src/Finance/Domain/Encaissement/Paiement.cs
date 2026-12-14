using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Finance.Domain.Caisse;
using Finance.Domain.Facturation;

namespace Finance.Domain.Encaissement;

/// <summary>Paiement d'un parent (FI-03) : espèces au guichet (confirmé tout de suite) ou Mobile Money (confirmé par le webhook de l'opérateur).</summary>
public sealed class Paiement : AggregateRoot<PaiementId>, ITenantOwned
{
    private readonly List<Imputation> _imputations = [];

#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Paiement()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private Paiement(PaiementId id, Guid tenantId, Guid eleve, EcheancierId echeancier, Money montant, ModePaiement mode, DateTimeOffset initieLe)
        : base(id)
    {
        TenantId = tenantId;
        Eleve = eleve;
        Echeancier = echeancier;
        Montant = montant;
        Mode = mode;
        InitieLe = initieLe;
        Statut = StatutPaiement.Initie;
    }

    public Guid TenantId { get; private set; }

    public Guid Eleve { get; private set; }

    public EcheancierId Echeancier { get; private set; }

    public Money Montant { get; private set; }

    public ModePaiement Mode { get; private set; }

    public StatutPaiement Statut { get; private set; }

    public DateTimeOffset InitieLe { get; private set; }

    public SessionDeCaisseId? Session { get; private set; }

    public Operateur? Operateur { get; private set; }

    public NumeroMobileMoney? NumeroPayeur { get; private set; }

    public ReferenceOperateur? Reference { get; private set; }

    public Recu? Recu { get; private set; }

    public IReadOnlyCollection<Imputation> Imputations => _imputations.AsReadOnly();

    /// <summary>Frais Mobile Money à la charge du parent (zéro par défaut).</summary>
    public Money FraisPayeur { get; private set; } = Money.Zero(Money.Xof);

    /// <summary>Montant débité au payeur : rapproché avec le relevé de l'opérateur.</summary>
    public Money MontantDebite => Montant + FraisPayeur;

    public static Result<Paiement> EncaisserEspeces(
        EcoleId ecole, Guid eleve, EcheancierId echeancier, Money montant, SessionDeCaisseId session, NumeroRecu numero, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(numero);
        ArgumentNullException.ThrowIfNull(temps);
        if (!MontantValide(montant))
        {
            return EncaissementErrors.MontantInvalide;
        }

        var paiement = new Paiement(PaiementId.Nouveau(), ecole.Value, eleve, echeancier, montant, ModePaiement.Especes, temps.GetUtcNow()) { Session = session };
        paiement.Confirmer(numero, paiement.InitieLe);
        return paiement;
    }

    /// <summary>FraisPayeur : frais ajoutés au montant débité (le reçu et l'imputation gardent Montant). Session : paiement initié au guichet.</summary>
    public static Result<Paiement> InitierMobileMoney(
        EcoleId ecole,
        Guid eleve,
        EcheancierId echeancier,
        Money montant,
        Operateur operateur,
        NumeroMobileMoney numeroPayeur,
        TimeProvider temps,
        Money? fraisPayeur = null,
        SessionDeCaisseId? session = null)
    {
        ArgumentNullException.ThrowIfNull(numeroPayeur);
        ArgumentNullException.ThrowIfNull(temps);
        if (!MontantValide(montant))
        {
            return EncaissementErrors.MontantInvalide;
        }

        return new Paiement(PaiementId.Nouveau(), ecole.Value, eleve, echeancier, montant, ModePaiement.MobileMoney, temps.GetUtcNow())
        {
            Operateur = operateur,
            NumeroPayeur = numeroPayeur,
            FraisPayeur = fraisPayeur ?? Money.Zero(montant.Currency),
            Session = session,
        };
    }

    /// <summary>Webhook de l'opérateur ; reçu deux fois avec la même référence, il ne crée rien de plus.</summary>
    public Result ConfirmerMobileMoney(ReferenceOperateur reference, NumeroRecu numero, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(reference);
        ArgumentNullException.ThrowIfNull(numero);
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut == StatutPaiement.Confirme && Mode == ModePaiement.MobileMoney)
        {
            return Reference == reference ? Result.Success() : Result.Failure(EncaissementErrors.AutreReference);
        }

        if (Statut != StatutPaiement.Initie || Mode != ModePaiement.MobileMoney)
        {
            return Result.Failure(EncaissementErrors.TransitionInterdite(Statut, StatutPaiement.Confirme));
        }

        Reference = reference;
        Confirmer(numero, temps.GetUtcNow());
        return Result.Success();
    }

    public Result Echouer(string raison, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutPaiement.Initie)
        {
            return Result.Failure(EncaissementErrors.TransitionInterdite(Statut, StatutPaiement.Echoue));
        }

        if (string.IsNullOrWhiteSpace(raison))
        {
            return Result.Failure(EncaissementErrors.RaisonObligatoire);
        }

        Statut = StatutPaiement.Echoue;
        Raise(new PaiementEchoue(Id, Eleve, raison.Trim(), temps.GetUtcNow()));
        return Result.Success();
    }

    /// <summary>Répartition décidée par ImputeurPaiement ; une seule fois, pour le montant exact.</summary>
    public Result EnregistrerImputations(IReadOnlyCollection<(EcheanceId Echeance, Money Montant)> parts)
    {
        ArgumentNullException.ThrowIfNull(parts);
        if (Statut != StatutPaiement.Confirme)
        {
            return Result.Failure(EncaissementErrors.TransitionInterdite(Statut, StatutPaiement.Confirme));
        }

        if (_imputations.Count > 0)
        {
            return Result.Failure(EncaissementErrors.DejaImpute);
        }

        if (parts.Count == 0 || parts.Any(p => p.Montant.Amount <= 0) || parts.Aggregate(Money.Zero(), (t, p) => t + p.Montant) != Montant)
        {
            return Result.Failure(EncaissementErrors.ImputationIncoherente);
        }

        _imputations.AddRange(parts.Select(p => Imputation.Creer(p.Echeance, p.Montant)));
        return Result.Success();
    }

    /// <summary>Annulation par contre-écriture (FI-04) : le reçu reste visible avec son motif.</summary>
    public Result AnnulerRecu(MotifAnnulation motif, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(motif);
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutPaiement.Confirme)
        {
            return Result.Failure(EncaissementErrors.TransitionInterdite(Statut, StatutPaiement.Annule));
        }

        var maintenant = temps.GetUtcNow();
        Statut = StatutPaiement.Annule;
        Recu!.Annuler(motif, maintenant);
        Raise(new RecuAnnule(Id, Eleve, Recu.Numero.Valeur, Montant, Mode, maintenant));
        return Result.Success();
    }

    private static bool MontantValide(Money montant) => montant.Amount > 0 && montant.Currency == Money.Xof;

    private void Confirmer(NumeroRecu numero, DateTimeOffset maintenant)
    {
        Statut = StatutPaiement.Confirme;
        Recu = Recu.Emettre(numero, maintenant);
        Raise(new PaiementRecu(Id, Echeancier, Eleve, Montant, Mode, Operateur, Reference?.Valeur, numero.Valeur, maintenant));
    }
}
