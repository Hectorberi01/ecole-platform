using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.Support;

namespace Plateforme.Application.Support.Commands.RevoquerAcces;

internal sealed class RevoquerAccesHandler(IAccesAssistanceRepository acces, TimeProvider temps)
    : ICommandHandler<RevoquerAccesCommand, Result>
{
    public async Task<Result> Handle(RevoquerAccesCommand request, CancellationToken cancellationToken)
    {
        var existant = await acces.GetAsync(new AccesAssistanceId(request.AccesId), cancellationToken);
        return existant is null
            ? Result.Failure(PlateformeErrors.AccesIntrouvable)
            : existant.Revoquer(temps);
    }
}
