using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Identite.Application.Abstractions;

namespace Identite.Application.Ecoles.Commands.ReactiverEcole;

internal sealed class ReactiverEcoleHandler(IEcoleRepository ecoles, TimeProvider temps) : ICommandHandler<ReactiverEcoleCommand, Result>
{
    public async Task<Result> Handle(ReactiverEcoleCommand request, CancellationToken cancellationToken)
    {
        var ecole = await ecoles.GetAsync(new EcoleId(request.EcoleId), cancellationToken);
        if (ecole is null)
        {
            return Result.Failure(IdentiteErrors.EcoleIntrouvable);
        }

        return ecole.EstActive ? Result.Success() : ecole.Reactiver(temps);
    }
}
