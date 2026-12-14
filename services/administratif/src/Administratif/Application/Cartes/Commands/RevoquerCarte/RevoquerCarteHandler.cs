using Administratif.Application.Abstractions;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Cartes.Commands.RevoquerCarte;

internal sealed class RevoquerCarteHandler(ICarteRepository cartes) : ICommandHandler<RevoquerCarteCommand, Result>
{
    public async Task<Result> Handle(RevoquerCarteCommand request, CancellationToken cancellationToken)
    {
        var carte = await cartes.DeLEleveAsync(request.EleveId, request.AnneeScolaireId, cancellationToken);
        return carte is null ? Result.Failure(AdministratifErrors.CarteIntrouvable) : carte.Revoquer();
    }
}
