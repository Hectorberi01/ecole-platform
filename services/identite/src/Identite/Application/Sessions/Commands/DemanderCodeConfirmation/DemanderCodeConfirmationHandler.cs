using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Identite.Application.Abstractions;
using Identite.Application.Sessions.Commands.DemanderOtp;
using Identite.Domain.Comptes;

namespace Identite.Application.Sessions.Commands.DemanderCodeConfirmation;

/// <summary>Même envoi (et même limite anti-abus par numéro) que la demande de code de connexion.</summary>
internal sealed class DemanderCodeConfirmationHandler(IUtilisateurRepository utilisateurs, IUtilisateurCourant courant, ISender sender)
    : ICommandHandler<DemanderCodeConfirmationCommand, Result<OtpEnvoye>>
{
    public async Task<Result<OtpEnvoye>> Handle(DemanderCodeConfirmationCommand request, CancellationToken cancellationToken)
    {
        var utilisateur = await utilisateurs.GetAsync(new UtilisateurId(courant.RequireId()), cancellationToken);
        if (utilisateur?.Telephone is not { } telephone)
        {
            return ComptesErrors.TelephoneInvalide;
        }

        return await sender.Send(new DemanderOtpCommand(telephone.Numero), cancellationToken);
    }
}
