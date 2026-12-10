using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using Identite.Application.Abstractions;
using Identite.Domain.Sessions;

namespace Identite.Application.Sessions.Commands.VerifierOtp;

internal sealed class VerifierOtpHandler(
    IDemandeOtpRepository demandes,
    IUtilisateurRepository utilisateurs,
    IHacheurSecret hacheur,
    OuvertureDeSession ouverture,
    IUnitOfWork uniteDeTravail,
    TimeProvider temps) : ICommandHandler<VerifierOtpCommand, Result<SessionOuverte>>
{
    public async Task<Result<SessionOuverte>> Handle(VerifierOtpCommand request, CancellationToken cancellationToken)
    {
        var demande = await demandes.GetAsync(new DemandeOtpId(request.DemandeId), cancellationToken);
        if (demande is null)
        {
            return SessionsErrors.OtpIncorrect;
        }

        var verification = demande.Verifier(CodeOtpHache.Depuis(hacheur.Empreinte(request.Code)).Value, temps);
        if (verification.IsFailure)
        {
            // L'essai consommé est enregistré malgré l'échec (blocage au troisième).
            await uniteDeTravail.SaveChangesAsync(cancellationToken);
            return verification.Error;
        }

        var utilisateur = await utilisateurs.ParTelephoneAsync(demande.Telephone, cancellationToken);
        if (utilisateur is null)
        {
            return SessionsErrors.OtpIncorrect;
        }

        return await ouverture.OuvrirAsync(utilisateur, request.AppareilId, request.AppareilLibelle, cancellationToken);
    }
}
