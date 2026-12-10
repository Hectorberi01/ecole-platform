using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Domain.Notes;

/// <summary>Correction d'une note après validation du bulletin : refusée sans l'accord du censeur, et tracée.</summary>
public sealed class DemandeModificationNote : AggregateRoot<DemandeModificationNoteId>, ITenantOwned
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private DemandeModificationNote()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private DemandeModificationNote(
        DemandeModificationNoteId id, Guid tenantId, EvaluationId evaluation, Guid eleve, Note? ancienne, Note? nouvelle, MotifModification motif, Guid demandeur)
        : base(id)
    {
        TenantId = tenantId;
        Evaluation = evaluation;
        Eleve = eleve;
        Ancienne = ancienne;
        Nouvelle = nouvelle;
        Motif = motif;
        Demandeur = demandeur;
        Statut = StatutDemandeModification.EnAttente;
    }

    public Guid TenantId { get; private set; }

    public EvaluationId Evaluation { get; private set; }

    public Guid Eleve { get; private set; }

    public Note? Ancienne { get; private set; }

    public Note? Nouvelle { get; private set; }

    public MotifModification Motif { get; private set; }

    public Guid Demandeur { get; private set; }

    public Guid? Decideur { get; private set; }

    public StatutDemandeModification Statut { get; private set; }

    public static Result<DemandeModificationNote> Demander(
        Evaluation evaluation, Guid eleve, decimal? nouvelleValeur, Guid demandeur, MotifModification motif, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(evaluation);
        ArgumentNullException.ThrowIfNull(motif);
        ArgumentNullException.ThrowIfNull(temps);
        if (!evaluation.EstVerrouillee)
        {
            return NotesErrors.PasVerrouillee;
        }

        var note = evaluation.Notes.SingleOrDefault(n => n.Id == eleve);
        if (note is null)
        {
            return NotesErrors.EleveSansNote;
        }

        Note? nouvelle = null;
        if (nouvelleValeur is not null)
        {
            var valeur = Note.Sur(evaluation.Bareme, nouvelleValeur.Value);
            if (valeur.IsFailure)
            {
                return valeur.Error;
            }

            nouvelle = valeur.Value;
        }

        var demande = new DemandeModificationNote(DemandeModificationNoteId.Nouveau(), evaluation.TenantId, evaluation.Id, eleve, note.Note, nouvelle, motif, demandeur);
        demande.Raise(new ModificationNoteDemandee(demande.Id, evaluation.Id, eleve, demandeur, temps.GetUtcNow()));
        return demande;
    }

    public Result Approuver(Guid censeur, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        var decision = Decider(censeur, StatutDemandeModification.Approuvee);
        if (decision.IsSuccess)
        {
            Raise(new ModificationNoteApprouvee(Id, Evaluation, Eleve, censeur, temps.GetUtcNow()));
        }

        return decision;
    }

    public Result Rejeter(Guid censeur) => Decider(censeur, StatutDemandeModification.Rejetee);

    private Result Decider(Guid censeur, StatutDemandeModification decision)
    {
        if (Statut != StatutDemandeModification.EnAttente)
        {
            return Result.Failure(NotesErrors.TransitionInterdite(Statut, decision));
        }

        if (censeur == Demandeur)
        {
            return Result.Failure(NotesErrors.AutoApprobation);
        }

        Statut = decision;
        Decideur = censeur;
        return Result.Success();
    }
}
