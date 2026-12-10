using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Identite.Application.Abstractions;
using Identite.Domain.Sessions;
using Identite.Domain.Comptes;

namespace Identite.Application.Sessions.Commands.ConfirmerOtp;

internal sealed class ConfirmerOtpHandler(
    IUtilisateurRepository utilisateurs,
    IDemandeOtpRepository demandes,
    IHacheurSecret hacheur,
    IUnitOfWork uniteDeTravail,
    IUtilisateurCourant courant,
    TimeProvider temps) : ICommandHandler<ConfirmerOtpCommand, Result>
{
    public async Task<Result> Handle(ConfirmerOtpCommand request, CancellationToken cancellationToken)
    {
        var utilisateur = await utilisateurs.GetAsync(new UtilisateurId(courant.RequireId()), cancellationToken);
        var demande = utilisateur?.Telephone is { } telephone ? await demandes.DerniereAsync(telephone, cancellationToken) : null;
        if (demande is null)
        {
            return Result.Failure(SessionsErrors.OtpIncorrect);
        }

        var verification = demande.Verifier(CodeOtpHache.Depuis(hacheur.Empreinte(request.Code)).Value, temps);
        if (verification.IsFailure)
        {
            // L'essai consommé est enregistré malgré l'échec (blocage au troisième).
            await uniteDeTravail.SaveChangesAsync(cancellationToken);
        }

        return verification;
    }
}
