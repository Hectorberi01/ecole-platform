using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Rh.Application.Abstractions;
using Rh.Domain.Affectations;

namespace Rh.Application.Affectations.Commands.RetirerAffectation;

internal sealed class RetirerAffectationHandler(IAffectationRepository affectations, TimeProvider temps) : ICommandHandler<RetirerAffectationCommand, Result>
{
    public async Task<Result> Handle(RetirerAffectationCommand request, CancellationToken cancellationToken)
    {
        var affectation = await affectations.GetAsync(new AffectationId(request.AffectationId), cancellationToken);
        return affectation is null ? Result.Failure(RhErrors.AffectationIntrouvable) : affectation.Retirer(temps);
    }
}
