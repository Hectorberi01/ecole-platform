using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Identite.Application.Sessions.Commands.DemanderOtp;

namespace Identite.Application.Sessions.Commands.DemanderCodeConfirmation;

/// <summary>Utilisateur connecté par téléphone : code envoyé à son numéro, pour confirmer une opération sensible (POST /auth/otp/confirmation).</summary>
[Autoriser]
[SansEcole]
public sealed record DemanderCodeConfirmationCommand : ICommand<Result<OtpEnvoye>>;
