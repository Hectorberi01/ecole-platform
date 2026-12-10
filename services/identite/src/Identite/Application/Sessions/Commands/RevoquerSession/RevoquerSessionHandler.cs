using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Identite.Application.Abstractions;
using Identite.Domain.Sessions;

namespace Identite.Application.Sessions.Commands.RevoquerSession;

internal sealed class RevoquerSessionHandler(ISessionRepository sessions, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<RevoquerSessionCommand, Result>
{
    public async Task<Result> Handle(RevoquerSessionCommand request, CancellationToken cancellationToken)
    {
        var session = await sessions.GetAsync(new SessionId(request.SessionId), cancellationToken);
        if (session is null || (session.Utilisateur.Value != courant.RequireId() && !courant.A(Roles.AdminPlateforme)))
        {
            return Result.Failure(IdentiteErrors.SessionIntrouvable);
        }

        return session.Revoquer(temps);
    }
}
