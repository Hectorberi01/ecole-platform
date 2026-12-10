using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Sessions.Commands.DemanderOtp;

/// <summary>Parent ou élève : demande un code par SMS. La réponse ne dit pas si le numéro a un compte.</summary>
[Public]
[SansEcole]
public sealed record DemanderOtpCommand(string Telephone) : ICommand<Result<OtpEnvoye>>;
