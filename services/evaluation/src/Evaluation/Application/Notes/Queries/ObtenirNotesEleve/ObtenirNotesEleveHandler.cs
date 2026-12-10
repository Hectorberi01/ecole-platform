using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Evaluation.Application.Abstractions;

namespace Evaluation.Application.Notes.Queries.ObtenirNotesEleve;

/// <summary>Le parent ne voit que ses enfants : contrôle par l'Api avec Scolarite (voir docs).</summary>
internal sealed class ObtenirNotesEleveHandler(ILecteurEvaluation lecteur) : IQueryHandler<ObtenirNotesEleveQuery, Result<IReadOnlyList<NoteEleveDto>>>
{
    public async Task<Result<IReadOnlyList<NoteEleveDto>>> Handle(ObtenirNotesEleveQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.NotesPublieesAsync(request.EleveId, request.PeriodeId, cancellationToken));
}
