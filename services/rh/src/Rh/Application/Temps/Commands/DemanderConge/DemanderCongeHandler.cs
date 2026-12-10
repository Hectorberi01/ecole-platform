using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;
using Rh.Application.Abstractions;
using Rh.Application.Echanges;
using Rh.Domain.Temps;

namespace Rh.Application.Temps.Commands.DemanderConge;

internal sealed class DemanderCongeHandler(IEmployeRepository employes, ICongeRepository conges, IUtilisateurCourant courant)
    : ICommandHandler<DemanderCongeCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(DemanderCongeCommand request, CancellationToken cancellationToken)
    {
        var employe = await employes.DuCompteAsync(courant.RequireId(), cancellationToken);
        if (employe is null)
        {
            return RhErrors.PasDeCompte;
        }

        var conge = Conge.Demander(new EcoleId(employe.TenantId), employe.Id, request.Type.VersDomaine(), request.Debut, request.Fin);
        if (conge.IsFailure)
        {
            return conge.Error;
        }

        conges.Add(conge.Value);
        return conge.Value.Id.Value;
    }
}
