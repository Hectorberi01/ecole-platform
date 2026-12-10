using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Scolarite.Domain.Eleves;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Domain.Inscriptions;

/// <summary>Inscription d'un élève dans une classe pour une année. La place est réservée dès la demande ; la validation suit le paiement des frais (SC-04).</summary>
/// <remarks>Les règles qui croisent élève, année et classe sont dans ServiceInscription : passer par lui.</remarks>
public sealed class Inscription : AggregateRoot<InscriptionId>, ITenantOwned
{
    public const int LongueurMaximaleMotif = 200;

    private Inscription(
        InscriptionId id, Guid tenantId, EleveId eleveId, AnneeScolaireId anneeScolaireId, ClasseId classeId, TypeInscription type, DateTimeOffset demandeeLe)
        : base(id)
    {
        TenantId = tenantId;
        EleveId = eleveId;
        AnneeScolaireId = anneeScolaireId;
        ClasseId = classeId;
        Type = type;
        DemandeeLe = demandeeLe;
        Statut = StatutInscription.Demandee;
    }

    public Guid TenantId { get; private set; }

    public EleveId EleveId { get; private set; }

    public AnneeScolaireId AnneeScolaireId { get; private set; }

    public ClasseId ClasseId { get; private set; }

    public TypeInscription Type { get; private set; }

    public StatutInscription Statut { get; private set; }

    public DateTimeOffset DemandeeLe { get; private set; }

    public DateTimeOffset? ValideeLe { get; private set; }

    public DateTimeOffset? AnnuleeLe { get; private set; }

    public DateTimeOffset? TransfereeLe { get; private set; }

    public string? MotifAnnulation { get; private set; }

    /// <summary>Occupe une place : demandée ou validée.</summary>
    public bool EstEnCours => Statut is StatutInscription.Demandee or StatutInscription.Validee;

    public static Result<Inscription> Demander(
        EcoleId ecole, EleveId eleveId, AnneeScolaireId anneeScolaireId, ClasseId classeId, TypeInscription type, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        var maintenant = temps.GetUtcNow();
        var inscription = new Inscription(InscriptionId.Nouveau(), ecole.Value, eleveId, anneeScolaireId, classeId, type, maintenant);
        inscription.Raise(new InscriptionDemandee(inscription.Id, inscription.TenantId, eleveId, anneeScolaireId, classeId, type, maintenant));
        return inscription;
    }

    /// <summary>Appelé quand Finance confirme le paiement des frais d'inscription.</summary>
    public Result Valider(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutInscription.Demandee)
        {
            return Result.Failure(InscriptionErrors.TransitionInterdite(Statut, StatutInscription.Validee));
        }

        var maintenant = temps.GetUtcNow();
        Statut = StatutInscription.Validee;
        ValideeLe = maintenant;
        if (Type == TypeInscription.Reinscription)
        {
            Raise(new EleveReinscrit(Id, TenantId, EleveId, AnneeScolaireId, ClasseId, maintenant));
        }
        else
        {
            Raise(new EleveInscrit(Id, TenantId, EleveId, AnneeScolaireId, ClasseId, Type == TypeInscription.Transfert, maintenant));
        }

        return Result.Success();
    }

    public Result Annuler(string motif, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (!EstEnCours)
        {
            return Result.Failure(InscriptionErrors.TransitionInterdite(Statut, StatutInscription.Annulee));
        }

        if (string.IsNullOrWhiteSpace(motif) || motif.Trim().Length > LongueurMaximaleMotif)
        {
            return Result.Failure(InscriptionErrors.MotifObligatoire);
        }

        var maintenant = temps.GetUtcNow();
        var etaitValidee = Statut == StatutInscription.Validee;
        Statut = StatutInscription.Annulee;
        AnnuleeLe = maintenant;
        MotifAnnulation = motif.Trim();
        Raise(new InscriptionAnnulee(Id, EleveId, AnneeScolaireId, etaitValidee, MotifAnnulation, maintenant));
        return Result.Success();
    }

    public Result ChangerDeClasse(ClasseId nouvelleClasse, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutInscription.Validee)
        {
            return Result.Failure(InscriptionErrors.ChangementDeClasseInterdit(Statut));
        }

        if (nouvelleClasse == ClasseId)
        {
            return Result.Failure(InscriptionErrors.MemeClasse);
        }

        var ancienne = ClasseId;
        ClasseId = nouvelleClasse;
        Raise(new EleveChangeDeClasse(Id, EleveId, ancienne, nouvelleClasse, temps.GetUtcNow()));
        return Result.Success();
    }

    /// <summary>L'élève est libéré vers une autre école : l'inscription reste dans l'historique mais ne compte plus.</summary>
    public Result MarquerTransferee(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutInscription.Validee)
        {
            return Result.Failure(InscriptionErrors.TransitionInterdite(Statut, StatutInscription.Transferee));
        }

        var maintenant = temps.GetUtcNow();
        Statut = StatutInscription.Transferee;
        TransfereeLe = maintenant;
        Raise(new InscriptionTransferee(Id, EleveId, ClasseId, maintenant));
        return Result.Success();
    }
}
