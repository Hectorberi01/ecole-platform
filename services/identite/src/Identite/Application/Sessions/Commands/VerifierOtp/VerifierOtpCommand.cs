using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Sessions.Commands.VerifierOtp;

[Public]
[SansEcole]
public sealed record VerifierOtpCommand(Guid DemandeId, string Code, string AppareilId, string? AppareilLibelle = null) : ICommand<Result<SessionOuverte>>;
