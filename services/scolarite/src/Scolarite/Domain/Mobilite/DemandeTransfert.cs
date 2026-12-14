using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Scolarite.Domain.Eleves;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Domain.Mobilite;

/// <summary>Transfert d'un élève entre deux écoles de la plateforme, avec l'accord du parent (PAS un tenant : concerne deux écoles).</summary>
/// <remarks>Demande, Consenti, Accepte, (Differe), Libere, DossierTransfere, Transfere, Accueilli. Même groupe scolaire : consentement et libération automatiques.</remarks>
public sealed class DemandeTransfert : AggregateRoot<DemandeTransfertId>
{
    private DemandeTransfert(
        DemandeTransfertId id, IdentiteEleveId identiteEleve, EcoleId ecoleOrigine, EleveId eleveOrigine, EcoleId ecoleAccueil, bool memeGroupe, DateTimeOffset demandeeLe)
        : base(id)
    {
        IdentiteEleve = identiteEleve;
        EcoleOrigine = ecoleOrigine;
        EleveOrigine = eleveOrigine;
        EcoleAccueil = ecoleAccueil;
        MemeGroupe = memeGroupe;
        DemandeeLe = demandeeLe;
        Statut = StatutTransfert.Demande;
    }

    public IdentiteEleveId IdentiteEleve { get; private set; }

    public EcoleId EcoleOrigine { get; private set; }

    public EleveId EleveOrigine { get; private set; }

    public EcoleId EcoleAccueil { get; private set; }

    public bool MemeGroupe { get; private set; }

    public StatutTransfert Statut { get; private set; }

    public DateTimeOffset DemandeeLe { get; private set; }

    public ClasseId? ClasseAccueil { get; private set; }

    public MotifReport? MotifReport { get; private set; }

    public DossierTransfert? Dossier { get; private set; }

    /// <summary>État civil transmis par l'école d'origine à l'étape 5 : l'école d'accueil n'a pas accès aux données de l'origine.</summary>
    public EtatCivil? EtatCivilTransmis { get; private set; }

    public EleveId? EleveAccueil { get; private set; }

    public string? MotifAnnulation { get; private set; }

    /// <summary>Étape 1 : le parent choisit la nouvelle école (ou lui remet un code de transfert).</summary>
    public static Result<DemandeTransfert> Demander(
        IdentiteEleveId identiteEleve, EcoleId ecoleOrigine, EleveId eleveOrigine, EcoleId ecoleAccueil, bool memeGroupe, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (ecoleOrigine == ecoleAccueil)
        {
            return TransfertErrors.MemeEcole;
        }

        var maintenant = temps.GetUtcNow();
        var demande = new DemandeTransfert(DemandeTransfertId.Nouveau(), identiteEleve, ecoleOrigine, eleveOrigine, ecoleAccueil, memeGroupe, maintenant);
        demande.Raise(new TransfertDemande(demande.Id, identiteEleve, ecoleOrigine, ecoleAccueil, maintenant));
        if (memeGroupe)
        {
            demande.Passer(StatutTransfert.Consenti);
            demande.Raise(new TransfertConsenti(demande.Id, Automatique: true, maintenant));
        }

        return demande;
    }

    /// <summary>Étape 2 : le parent autorise le partage du dossier (OTP vérifié par le service Identité).</summary>
    public Result Consentir(TimeProvider temps) =>
        Transition(StatutTransfert.Demande, StatutTransfert.Consenti, temps, maintenant => new TransfertConsenti(Id, Automatique: false, maintenant));

    /// <summary>Étape 3 : la nouvelle école accepte selon les places de la classe d'accueil.</summary>
    public Result Accepter(ClasseId classeAccueil, int placesDisponibles, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        ArgumentOutOfRangeException.ThrowIfNegative(placesDisponibles);
        if (Statut != StatutTransfert.Consenti)
        {
            return Result.Failure(TransfertErrors.TransitionInterdite(Statut, StatutTransfert.Accepte));
        }

        if (placesDisponibles == 0)
        {
            return Result.Failure(TransfertErrors.PasDePlace);
        }

        var maintenant = temps.GetUtcNow();
        ClasseAccueil = classeAccueil;
        Passer(StatutTransfert.Accepte);
        Raise(new TransfertAccepte(Id, EcoleAccueil, classeAccueil, maintenant));
        if (MemeGroupe)
        {
            Passer(StatutTransfert.Libere);
            Raise(new EleveLibere(Id, EcoleOrigine, Automatique: true, maintenant));
        }

        return Result.Success();
    }

    /// <summary>Étape 4 bis : l'école d'origine diffère la libération, avec un motif visible du parent.</summary>
    public Result Differer(MotifReport motif, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(motif);
        var resultat = Transition(StatutTransfert.Accepte, StatutTransfert.Differe, temps, maintenant => new TransfertDiffere(Id, motif.Texte, maintenant));
        if (resultat.IsSuccess)
        {
            MotifReport = motif;
        }

        return resultat;
    }

    /// <summary>Étape 4 : l'école d'origine délivre le certificat de radiation (exeat).</summary>
    public Result Liberer(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut is not (StatutTransfert.Accepte or StatutTransfert.Differe))
        {
            return Result.Failure(TransfertErrors.TransitionInterdite(Statut, StatutTransfert.Libere));
        }

        Passer(StatutTransfert.Libere);
        Raise(new EleveLibere(Id, EcoleOrigine, Automatique: false, temps.GetUtcNow()));
        return Result.Success();
    }

    /// <summary>Étape 5 : le dossier (état civil, tuteurs, bulletins publiés...) part vers la nouvelle école.</summary>
    public Result TransfererDossier(DossierTransfert dossier, EtatCivil etatCivil, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        ArgumentNullException.ThrowIfNull(etatCivil);
        var resultat = Transition(
            StatutTransfert.Libere, StatutTransfert.DossierTransfere, temps, maintenant => new DossierTransfere(Id, EcoleAccueil, dossier.Elements, maintenant));
        if (resultat.IsSuccess)
        {
            Dossier = dossier;
            EtatCivilTransmis = etatCivil;
        }

        return resultat;
    }

    /// <summary>Étape 6 : clôture à l'origine (inscription transférée, échéances futures annulées par Finance, solde conservé).</summary>
    public Result CloturerALOrigine(TimeProvider temps) =>
        Transition(StatutTransfert.DossierTransfere, StatutTransfert.Transfere, temps, maintenant => new EleveTransfere(Id, IdentiteEleve, EcoleOrigine, EleveOrigine, maintenant));

    /// <summary>Étape 7 : l'élève est inscrit dans la nouvelle école sous un nouveau matricule local.</summary>
    public Result ConfirmerAccueil(EleveId eleveAccueil, TimeProvider temps)
    {
        var resultat = Transition(
            StatutTransfert.Transfere, StatutTransfert.Accueilli, temps, maintenant => new EleveAccueilliParTransfert(Id, IdentiteEleve, EcoleAccueil, eleveAccueil, maintenant));
        if (resultat.IsSuccess)
        {
            EleveAccueil = eleveAccueil;
        }

        return resultat;
    }

    /// <summary>Annulation possible tant que l'élève n'est pas libéré.</summary>
    public Result Annuler(string motif, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut is not (StatutTransfert.Demande or StatutTransfert.Consenti or StatutTransfert.Accepte or StatutTransfert.Differe))
        {
            return Result.Failure(TransfertErrors.TransitionInterdite(Statut, StatutTransfert.Annule));
        }

        if (string.IsNullOrWhiteSpace(motif))
        {
            return Result.Failure(TransfertErrors.MotifAnnulationObligatoire);
        }

        MotifAnnulation = motif.Trim();
        Passer(StatutTransfert.Annule);
        Raise(new TransfertAnnule(Id, MotifAnnulation, temps.GetUtcNow()));
        return Result.Success();
    }

    /// <summary>L'école d'accueil refuse avant d'avoir accepté ; le motif est visible du parent.</summary>
    public Result Refuser(string motif, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut is not (StatutTransfert.Demande or StatutTransfert.Consenti))
        {
            return Result.Failure(TransfertErrors.TransitionInterdite(Statut, StatutTransfert.Annule));
        }

        if (string.IsNullOrWhiteSpace(motif))
        {
            return Result.Failure(TransfertErrors.MotifAnnulationObligatoire);
        }

        MotifAnnulation = $"Refusé par l'école d'accueil : {motif.Trim()}";
        Passer(StatutTransfert.Annule);
        Raise(new TransfertAnnule(Id, MotifAnnulation, temps.GetUtcNow()));
        return Result.Success();
    }

    private Result Transition(StatutTransfert attendu, StatutTransfert suivant, TimeProvider temps, Func<DateTimeOffset, IDomainEvent> evenement)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != attendu)
        {
            return Result.Failure(TransfertErrors.TransitionInterdite(Statut, suivant));
        }

        Passer(suivant);
        Raise(evenement(temps.GetUtcNow()));
        return Result.Success();
    }

    private void Passer(StatutTransfert statut) => Statut = statut;
}
