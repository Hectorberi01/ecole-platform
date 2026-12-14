using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Identite.Application.Abstractions;
using Identite.Application.Echanges;

namespace Identite.Application.Ecoles.Queries.ParametresEcole;

internal sealed class ParametresEcoleHandler(IEcoleRepository ecoles, IUtilisateurCourant courant) : IQueryHandler<ParametresEcoleQuery, Result<ParametresEcoleDto>>
{
    public async Task<Result<ParametresEcoleDto>> Handle(ParametresEcoleQuery request, CancellationToken cancellationToken)
    {
        var ecole = await ecoles.GetAsync(new EcoleId(courant.RequireEcoleId()), cancellationToken);
        if (ecole is null)
        {
            return IdentiteErrors.EcoleIntrouvable;
        }

        var p = ecole.Parametres;
        return new ParametresEcoleDto(ecole.Nom.Valeur, p.TypePeriode.VersDto(), p.Bareme, p.Devise, p.Logo, ecole.Adresse, ecole.Telephone, ecole.Email);
    }
}
