using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Evaluation.Application.Abstractions;
using Evaluation.Domain.Notes;

namespace Evaluation.Application.Notes.Commands.SaisirNotes;

internal sealed class SaisirNotesHandler(IEvaluationRepository evaluations, IUtilisateurCourant courant, TimeProvider temps) : ICommandHandler<SaisirNotesCommand, Result>
{
    public async Task<Result> Handle(SaisirNotesCommand request, CancellationToken cancellationToken)
    {
        var evaluation = await evaluations.GetAsync(new EvaluationId(request.EvaluationId), cancellationToken);
        return evaluation is null
            ? Result.Failure(EvaluationErrors.EvaluationIntrouvable)
            : evaluation.SaisirNotes(courant.RequireId(), request.Notes.Select(n => (n.EleveId, n.Valeur)).ToList(), temps);
    }
}
