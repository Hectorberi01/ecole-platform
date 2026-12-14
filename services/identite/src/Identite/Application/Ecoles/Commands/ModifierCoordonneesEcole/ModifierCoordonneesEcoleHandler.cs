using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Identite.Application.Abstractions;

namespace Identite.Application.Ecoles.Commands.ModifierCoordonneesEcole;

internal sealed class ModifierCoordonneesEcoleHandler(IEcoleRepository ecoles, IUtilisateurCourant courant) : ICommandHandler<ModifierCoordonneesEcoleCommand, Result>
{
    public async Task<Result> Handle(ModifierCoordonneesEcoleCommand request, CancellationToken cancellationToken)
    {
        var ecole = await ecoles.GetAsync(new EcoleId(courant.RequireEcoleId()), cancellationToken);
        return ecole is null ? Result.Failure(IdentiteErrors.EcoleIntrouvable) : ecole.ModifierCoordonnees(request.Adresse, request.Telephone, request.Email);
    }
}
