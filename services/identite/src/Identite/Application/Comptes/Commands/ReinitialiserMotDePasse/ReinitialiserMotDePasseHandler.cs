using System.Security.Cryptography;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Identite.Application.Abstractions;
using Identite.Domain.Comptes;

namespace Identite.Application.Comptes.Commands.ReinitialiserMotDePasse;

internal sealed class ReinitialiserMotDePasseHandler(
    IUtilisateurRepository utilisateurs,
    ISessionRepository sessions,
    IHacheurSecret hacheur,
    IUtilisateurCourant courant,
    TimeProvider temps) : ICommandHandler<ReinitialiserMotDePasseCommand, Result<string>>
{
    private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789";

    public async Task<Result<string>> Handle(ReinitialiserMotDePasseCommand request, CancellationToken cancellationToken)
    {
        var utilisateur = await utilisateurs.GetAsync(new UtilisateurId(request.UtilisateurId), cancellationToken);
        var gere = CompteGere.Verifier(utilisateur, courant);
        if (gere.IsFailure)
        {
            return gere.Error;
        }

        var brut = RandomNumberGenerator.GetString(Alphabet, 16);
        var motDePasse = $"{brut[..4]}-{brut[4..8]}-{brut[8..12]}-{brut[12..]}";
        var hache = MotDePasseHache.Depuis(hacheur.HacherMotDePasse(motDePasse));
        var change = hache.IsSuccess ? utilisateur!.ChangerMotDePasse(hache.Value) : Result.Failure(hache.Error);
        if (change.IsFailure)
        {
            return change.Error;
        }

        await FermerSessions.ToutesAsync(sessions, utilisateur!.Id, temps, cancellationToken);
        return motDePasse;
    }
}
