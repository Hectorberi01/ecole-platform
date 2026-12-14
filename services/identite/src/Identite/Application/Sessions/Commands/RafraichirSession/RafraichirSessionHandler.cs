using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Identite.Application.Abstractions;
using Identite.Domain.Sessions;

namespace Identite.Application.Sessions.Commands.RafraichirSession;

internal sealed class RafraichirSessionHandler(
    ISessionRepository sessions,
    IUtilisateurRepository utilisateurs,
    IHacheurSecret hacheur,
    OuvertureDeSession ouverture,
    IUnitOfWork uniteDeTravail,
    TimeProvider temps) : ICommandHandler<RafraichirSessionCommand, Result<SessionOuverte>>
{
    public async Task<Result<SessionOuverte>> Handle(RafraichirSessionCommand request, CancellationToken cancellationToken)
    {
        var session = await sessions.GetAsync(new SessionId(request.SessionId), cancellationToken);
        if (session is null)
        {
            return IdentiteErrors.SessionIntrouvable;
        }

        var nouveau = hacheur.GenererJeton();
        var renouvellement = session.Renouveler(ouverture.Empreinte(request.JetonRafraichissement), ouverture.Empreinte(nouveau), temps);
        if (renouvellement.IsFailure)
        {
            // Jeton rejoué (vol probable) ou session expirée : la révocation est enregistrée.
            await uniteDeTravail.SaveChangesAsync(cancellationToken);
            return renouvellement.Error;
        }

        var utilisateur = await utilisateurs.GetAsync(session.Utilisateur, cancellationToken);
        if (utilisateur is null || utilisateur.EstBloque)
        {
            return IdentiteErrors.CompteBloque;
        }

        if (utilisateur.EstDesactive)
        {
            return IdentiteErrors.CompteDesactive;
        }

        return await ouverture.EmettreAsync(utilisateur, session, nouveau, request.EcoleId, cancellationToken);
    }
}
