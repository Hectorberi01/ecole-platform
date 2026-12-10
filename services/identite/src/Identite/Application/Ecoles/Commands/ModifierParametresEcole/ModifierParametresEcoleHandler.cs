using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;
using Identite.Application.Abstractions;
using Identite.Application.Echanges;
using Identite.Domain.Tenants;

namespace Identite.Application.Ecoles.Commands.ModifierParametresEcole;

internal sealed class ModifierParametresEcoleHandler(IEcoleRepository ecoles, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<ModifierParametresEcoleCommand, Result>
{
    public async Task<Result> Handle(ModifierParametresEcoleCommand request, CancellationToken cancellationToken)
    {
        var ecole = await ecoles.GetAsync(new EcoleId(courant.RequireEcoleId()), cancellationToken);
        if (ecole is null)
        {
            return Result.Failure(IdentiteErrors.EcoleIntrouvable);
        }

        var parametres = ParametresEcole.Creer(request.TypePeriode.VersDomaine(), request.Bareme, request.Devise, request.Logo);
        return parametres.IsFailure ? Result.Failure(parametres.Error) : ecole.ModifierParametres(parametres.Value, temps);
    }
}
