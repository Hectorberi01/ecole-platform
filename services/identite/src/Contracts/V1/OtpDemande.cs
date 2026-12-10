namespace Identite.Contracts.V1;

/// <summary>Topic otp : Code EN CLAIR, à envoyer par SMS au numéro (E.164) avant ExpireLe, jamais journalisé.</summary>
public sealed record OtpDemande(Guid DemandeOtpId, string Telephone, string Code, DateTimeOffset ExpireLe);
