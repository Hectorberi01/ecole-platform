using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Evaluation.Application.Abstractions;

namespace Evaluation.Application.Notes.Queries.SuiviSaisieNotes;

internal sealed class SuiviSaisieNotesHandler(ILecteurEvaluation lecteur) : IQueryHandler<SuiviSaisieNotesQuery, Result<IReadOnlyList<SuiviMatiereDto>>>
{
    public async Task<Result<IReadOnlyList<SuiviMatiereDto>>> Handle(SuiviSaisieNotesQuery request, CancellationToken cancellationToken) =>
        Result.Success(await lecteur.SuiviAsync(request.ClasseId, request.PeriodeId, cancellationToken));
}
