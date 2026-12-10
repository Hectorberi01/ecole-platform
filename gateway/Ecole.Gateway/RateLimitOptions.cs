namespace Ecole.Gateway;

public sealed class RateLimitOptions
{
    public int PermitLimit { get; init; } = 600;

    public TimeSpan Window { get; init; } = TimeSpan.FromMinutes(1);

    /// <summary>Requêtes par fenêtre et par IP sur les routes publiques (OTP, vérifications, webhooks).</summary>
    public int PublicPermitLimit { get; init; } = 60;
}
