using Administratif.Application.Abstractions;
using Administratif.Application.Echanges;
using Administratif.Domain.Examens;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Domain;

namespace Administratif.Application.Examens.Commands.OuvrirSessionExamen;

internal sealed class OuvrirSessionExamenHandler(ISessionExamenRepository sessions, IUtilisateurCourant courant) : ICommandHandler<OuvrirSessionExamenCommand, Result<Guid>>
{
    public Task<Result<Guid>> Handle(OuvrirSessionExamenCommand request, CancellationToken cancellationToken)
    {
        var session = SessionExamen.Ouvrir(new EcoleId(courant.RequireEcoleId()), request.Type.VersDomaine(), request.Annee, DateLimiteInscription.Le(request.DateLimiteInscription));
        sessions.Add(session);
        return Task.FromResult(Result.Success(session.Id.Value));
    }
}
