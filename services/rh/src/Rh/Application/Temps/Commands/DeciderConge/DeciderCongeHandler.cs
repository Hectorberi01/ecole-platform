using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Rh.Application.Abstractions;
using Rh.Domain.Temps;

namespace Rh.Application.Temps.Commands.DeciderConge;

internal sealed class DeciderCongeHandler(ICongeRepository conges, TimeProvider temps) : ICommandHandler<DeciderCongeCommand, Result>
{
    public async Task<Result> Handle(DeciderCongeCommand request, CancellationToken cancellationToken)
    {
        var conge = await conges.GetAsync(new CongeId(request.CongeId), cancellationToken);
        if (conge is null)
        {
            return Result.Failure(RhErrors.CongeIntrouvable);
        }

        return request.Accorde ? conge.Accorder(await conges.AccordesAsync(conge.Employe, cancellationToken), temps) : conge.Refuser();
    }
}
