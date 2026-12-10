using Evaluation.Application.Notes.Queries.ObtenirNotesEleve;
using Evaluation.Application.Notes.Queries.SuiviSaisieNotes;

namespace Evaluation.Application.Abstractions;

/// <summary>Modèles de lecture de l'école courante (SQL, sans agrégat).</summary>
public interface ILecteurEvaluation
{
    Task<IReadOnlyList<NoteEleveDto>> NotesPublieesAsync(Guid eleve, Guid? periode, CancellationToken cancellationToken);

    Task<IReadOnlyList<SuiviMatiereDto>> SuiviAsync(Guid classe, Guid periode, CancellationToken cancellationToken);
}
