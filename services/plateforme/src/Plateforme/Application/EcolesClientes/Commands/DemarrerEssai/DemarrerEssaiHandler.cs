using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Plateforme.Application.Abstractions;

namespace Plateforme.Application.EcolesClientes.Commands.DemarrerEssai;

internal sealed class DemarrerEssaiHandler(IEcoleClienteRepository ecoles, TimeProvider temps) : ICommandHandler<DemarrerEssaiCommand, Result>
{
    public async Task<Result> Handle(DemarrerEssaiCommand request, CancellationToken cancellationToken)
    {
        var ecole = await ecoles.GetAsync(new EcoleId(request.EcoleId), cancellationToken);
        return ecole is null ? Result.Failure(PlateformeErrors.EcoleIntrouvable) : ecole.DemarrerEssai(request.Jours, temps);
    }
}
