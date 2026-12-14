using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Identite.Application.Abstractions;
using Identite.Domain.Comptes;

namespace Identite.Application.Comptes.Commands.DesactiverCompte;

internal sealed class DesactiverCompteHandler(IUtilisateurRepository utilisateurs, ISessionRepository sessions, IUtilisateurCourant courant, TimeProvider temps)
    : ICommandHandler<DesactiverCompteCommand, Result>
{
    public async Task<Result> Handle(DesactiverCompteCommand request, CancellationToken cancellationToken)
    {
        var utilisateur = await utilisateurs.GetAsync(new UtilisateurId(request.UtilisateurId), cancellationToken);
        var gere = CompteGere.Verifier(utilisateur, courant);
        if (gere.IsFailure)
        {
            return gere;
        }

        var desactive = utilisateur!.Desactiver();
        if (desactive.IsSuccess)
        {
            await FermerSessions.ToutesAsync(sessions, utilisateur.Id, temps, cancellationToken);
        }

        return desactive;
    }
}
