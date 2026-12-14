using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Evaluation.Application.Abstractions;
using Evaluation.Application.Echanges;

namespace Evaluation.Application.Conseil.Commands.RetirerDecisionConseil;

internal sealed class RetirerDecisionConseilHandler(IConseilDeClasseRepository conseils) : ICommandHandler<RetirerDecisionConseilCommand, Result>
{
    public async Task<Result> Handle(RetirerDecisionConseilCommand request, CancellationToken cancellationToken)
    {
        var conseil = await conseils.DeLaClasseAsync(request.ClasseId, request.PeriodeId, cancellationToken);
        return conseil is null ? Result.Success() : conseil.RetirerDecision(request.EleveId, request.Categorie.VersDomaine());
    }
}
