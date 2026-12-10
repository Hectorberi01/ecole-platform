namespace Finance.Api.Webhooks;

/// <summary>Notification normalisée (l'adaptateur de chaque opérateur s'y ramène).</summary>
public sealed record NotificationOperateur(Guid PaiementId, bool Reussi, string? ReferenceOperateur, string? Raison = null);
