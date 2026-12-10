using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;
using Rh.Application.Abstractions;
using Rh.Application.Echanges;
using Rh.Domain.Personnel;

namespace Rh.Application.Personnel.Commands.EmbaucherEmploye;

internal sealed class EmbaucherEmployeHandler(IEmployeRepository employes, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<EmbaucherEmployeCommand, Result<Guid>>
{
    public Task<Result<Guid>> Handle(EmbaucherEmployeCommand request, CancellationToken cancellationToken)
    {
        var employe = Employe.Embaucher(new EcoleId(courant.RequireEcoleId()), request.Nom, request.Prenoms, request.UtilisateurId, request.Poste.VersDomaine(), request.DateEmbauche, temps);
        if (employe.IsFailure)
        {
            return Task.FromResult(Result.Failure<Guid>(employe.Error));
        }

        employes.Add(employe.Value);
        return Task.FromResult(Result.Success(employe.Value.Id.Value));
    }
}
