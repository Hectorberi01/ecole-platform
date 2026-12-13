using Evaluation.Application.Bulletins.Queries.EtatBulletins;
using Evaluation.Application.Conseil.Queries.ListerConseils;
using Evaluation.Application.Notes.Queries.ListerDemandesModification;
using Evaluation.Application.Notes.Queries.ListerEvaluations;
using Evaluation.Application.Notes.Queries.ObtenirNotesEleve;
using Evaluation.Application.Notes.Queries.SuiviSaisieNotes;
using Evaluation.Application.Programme.Queries.ListerPlans;

namespace Evaluation.Application.Abstractions;

/// <summary>Modèles de lecture de l'école courante (SQL, sans agrégat).</summary>
public interface ILecteurEvaluation
{
    Task<IReadOnlyList<NoteEleveDto>> NotesPublieesAsync(Guid eleve, Guid? periode, CancellationToken cancellationToken);

    Task<IReadOnlyList<SuiviMatiereDto>> SuiviAsync(Guid classe, Guid periode, CancellationToken cancellationToken);

    Task<IReadOnlyList<PlanDto>> PlansAsync(Guid? annee, CancellationToken cancellationToken);

    Task<IReadOnlyList<EvaluationDto>> EvaluationsAsync(Guid? periode, Guid? classe, CancellationToken cancellationToken);

    Task<IReadOnlyList<DemandeModificationDto>> DemandesAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<EtatBulletinsClasseDto>> EtatBulletinsAsync(Guid periode, CancellationToken cancellationToken);

    Task<IReadOnlyList<ConseilDto>> ConseilsAsync(Guid periode, CancellationToken cancellationToken);
}
