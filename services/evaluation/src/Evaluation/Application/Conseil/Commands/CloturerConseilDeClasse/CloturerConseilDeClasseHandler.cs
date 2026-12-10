using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Evaluation.Application.Abstractions;

namespace Evaluation.Application.Conseil.Commands.CloturerConseilDeClasse;

internal sealed class CloturerConseilDeClasseHandler(IConseilDeClasseRepository conseils, TimeProvider temps) : ICommandHandler<CloturerConseilDeClasseCommand, Result>
{
    public async Task<Result> Handle(CloturerConseilDeClasseCommand request, CancellationToken cancellationToken)
    {
        var conseil = await conseils.DeLaClasseAsync(request.ClasseId, request.PeriodeId, cancellationToken);
        return conseil is null ? Result.Failure(EvaluationErrors.ConseilIntrouvable) : conseil.Cloturer(temps);
    }
}
