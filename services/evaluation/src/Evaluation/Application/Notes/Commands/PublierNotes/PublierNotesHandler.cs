using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Evaluation.Application.Abstractions;
using Evaluation.Domain.Notes;

namespace Evaluation.Application.Notes.Commands.PublierNotes;

internal sealed class PublierNotesHandler(IEvaluationRepository evaluations, TimeProvider temps) : ICommandHandler<PublierNotesCommand, Result>
{
    public async Task<Result> Handle(PublierNotesCommand request, CancellationToken cancellationToken)
    {
        var evaluation = await evaluations.GetAsync(new EvaluationId(request.EvaluationId), cancellationToken);
        return evaluation is null ? Result.Failure(EvaluationErrors.EvaluationIntrouvable) : evaluation.Publier(temps);
    }
}
