namespace Scolarite.Application.Abstractions;

/// <summary>
/// Confirme un code OTP envoyé à l'utilisateur courant (demandé via Identité POST /auth/otp).
/// Infra : appel interne à Identité.
/// </summary>
public interface IConfirmationOtp
{
    Task<bool> ConfirmerAsync(Guid utilisateurId, string code, CancellationToken cancellationToken);
}
