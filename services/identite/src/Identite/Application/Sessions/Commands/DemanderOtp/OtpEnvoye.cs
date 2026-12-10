namespace Identite.Application.Sessions.Commands.DemanderOtp;

public sealed record OtpEnvoye(Guid DemandeId, DateTimeOffset ExpireLe);
