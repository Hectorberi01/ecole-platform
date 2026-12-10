using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Identite.Application.Abstractions;
using Identite.Domain.Comptes;

namespace Identite.Application.Sessions.Commands.SeConnecterParMotDePasse;

internal sealed class SeConnecterParMotDePasseHandler(
    IUtilisateurRepository utilisateurs,
    IHacheurSecret hacheur,
    OuvertureDeSession ouverture) : ICommandHandler<SeConnecterParMotDePasseCommand, Result<SessionOuverte>>
{
    public async Task<Result<SessionOuverte>> Handle(SeConnecterParMotDePasseCommand request, CancellationToken cancellationToken)
    {
        // Même erreur pour un e-mail inconnu et un mauvais mot de passe.
        var email = Email.Depuis(request.Email);
        if (email.IsFailure)
        {
            return IdentiteErrors.IdentifiantsInvalides;
        }

        var utilisateur = await utilisateurs.ParEmailAsync(email.Value, cancellationToken);
        if (utilisateur?.MotDePasse is null || !hacheur.VerifierMotDePasse(request.MotDePasse, utilisateur.MotDePasse))
        {
            return IdentiteErrors.IdentifiantsInvalides;
        }

        return await ouverture.OuvrirAsync(utilisateur, request.AppareilId, request.AppareilLibelle, cancellationToken);
    }
}
