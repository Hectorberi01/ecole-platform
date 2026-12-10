using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Plateforme.Application.Abstractions;

namespace Plateforme.Application.Abonnements.Commands.SuspendreAbonnement;

internal sealed class SuspendreAbonnementHandler(IAbonnementRepository abonnements, IEcoleClienteRepository ecoles, TimeProvider temps)
    : ICommandHandler<SuspendreAbonnementCommand, Result>
{
    public async Task<Result> Handle(SuspendreAbonnementCommand request, CancellationToken cancellationToken)
    {
        var abonnement = await abonnements.EnCoursAsync(new EcoleId(request.EcoleId), cancellationToken);
        if (abonnement is null)
        {
            return Result.Failure(PlateformeErrors.AbonnementIntrouvable);
        }

        var suspension = abonnement.Suspendre(temps);
        if (suspension.IsFailure)
        {
            return suspension;
        }

        var ecole = await ecoles.GetAsync(abonnement.Ecole, cancellationToken);
        return ecole is null ? Result.Failure(PlateformeErrors.EcoleIntrouvable) : ecole.Suspendre(request.Motif, temps);
    }
}
