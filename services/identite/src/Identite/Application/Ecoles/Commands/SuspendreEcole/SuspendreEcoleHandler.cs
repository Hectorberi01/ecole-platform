using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Identite.Application.Abstractions;
using Identite.Domain.Tenants;

namespace Identite.Application.Ecoles.Commands.SuspendreEcole;

internal sealed class SuspendreEcoleHandler(IEcoleRepository ecoles, TimeProvider temps) : ICommandHandler<SuspendreEcoleCommand, Result>
{
    public async Task<Result> Handle(SuspendreEcoleCommand request, CancellationToken cancellationToken)
    {
        var ecole = await ecoles.GetAsync(new EcoleId(request.EcoleId), cancellationToken);
        if (ecole is null)
        {
            return Result.Failure(IdentiteErrors.EcoleIntrouvable);
        }

        return ecole.Statut == StatutEcole.Suspendue ? Result.Success() : ecole.Suspendre(request.Motif, temps);
    }
}
