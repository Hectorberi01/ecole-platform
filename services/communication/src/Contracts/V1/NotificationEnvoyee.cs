namespace Communication.Contracts.V1;

/// <summary>Topic notification : Canal = Push, Sms, Email ou WhatsApp. SegmentsSms sert au décompte des crédits (0 hors SMS).</summary>
public sealed record NotificationEnvoyee(Guid NotificationId, string Canal, int SegmentsSms, DateTimeOffset EnvoyeeLe, int? SegmentsAchetes = null);
