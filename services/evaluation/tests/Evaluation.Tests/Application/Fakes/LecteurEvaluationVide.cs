using Evaluation.Application.Abstractions;
using Evaluation.Application.Notes.Queries.ObtenirNotesEleve;
using Evaluation.Application.Notes.Queries.SuiviSaisieNotes;

namespace Evaluation.Tests.Application.Fakes;

/// <summary>Lectures SQL testées sur SQL Server (Infrastructure) ; ici, rien à lire.</summary>
public sealed class LecteurEvaluationVide : ILecteurEvaluation
{
    public Task<IReadOnlyList<NoteEleveDto>> NotesPublieesAsync(Guid eleve, Guid? periode, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<NoteEleveDto>>([]);

    public Task<IReadOnlyList<SuiviMatiereDto>> SuiviAsync(Guid classe, Guid periode, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<SuiviMatiereDto>>([]);
}
