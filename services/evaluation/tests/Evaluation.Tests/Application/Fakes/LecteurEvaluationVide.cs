using Evaluation.Application.Abstractions;
using Evaluation.Application.Bulletins.Queries.EtatBulletins;
using Evaluation.Application.Conseil.Queries.ListerConseils;
using Evaluation.Application.Notes.Queries.ListerDemandesModification;
using Evaluation.Application.Notes.Queries.ListerEvaluations;
using Evaluation.Application.Notes.Queries.ObtenirNotesEleve;
using Evaluation.Application.Notes.Queries.SuiviSaisieNotes;
using Evaluation.Application.Programme.Queries.ListerPlans;

namespace Evaluation.Tests.Application.Fakes;

/// <summary>Lectures SQL testées sur SQL Server (Infrastructure) ; ici, rien à lire.</summary>
public sealed class LecteurEvaluationVide : ILecteurEvaluation
{
    public Task<IReadOnlyList<NoteEleveDto>> NotesPublieesAsync(Guid eleve, Guid? periode, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<NoteEleveDto>>([]);

    public Task<IReadOnlyList<SuiviMatiereDto>> SuiviAsync(Guid classe, Guid periode, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<SuiviMatiereDto>>([]);

    public Task<IReadOnlyList<PlanDto>> PlansAsync(Guid? annee, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<PlanDto>>([]);

    public Task<IReadOnlyList<EvaluationDto>> EvaluationsAsync(Guid? periode, Guid? classe, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<EvaluationDto>>([]);

    public Task<IReadOnlyList<DemandeModificationDto>> DemandesAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<DemandeModificationDto>>([]);

    public Task<IReadOnlyList<EtatBulletinsClasseDto>> EtatBulletinsAsync(Guid periode, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<EtatBulletinsClasseDto>>([]);

    public Task<IReadOnlyList<ConseilDto>> ConseilsAsync(Guid periode, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<ConseilDto>>([]);
}
