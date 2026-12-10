using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Plateforme.Application.Abstractions;

namespace Plateforme.Application.EcolesClientes.Commands.SuspendreEssaisExpires;

internal sealed class SuspendreEssaisExpiresHandler(IEcoleClienteRepository ecoles, TimeProvider temps)
    : ICommandHandler<SuspendreEssaisExpiresCommand, Result<int>>
{
    public const string Motif = "Fin de la période d'essai.";

    public async Task<Result<int>> Handle(SuspendreEssaisExpiresCommand request, CancellationToken cancellationToken)
    {
        var suspendues = 0;
        foreach (var ecole in await ecoles.EssaisExpiresAsync(request.Date, cancellationToken))
        {
            if (ecole.Suspendre(Motif, temps).IsSuccess)
            {
                suspendues++;
            }
        }

        return suspendues;
    }
}
