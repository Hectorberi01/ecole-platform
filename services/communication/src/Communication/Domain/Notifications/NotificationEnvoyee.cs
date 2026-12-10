using BuildingBlocks.Domain;

namespace Communication.Domain.Notifications;

public sealed record NotificationEnvoyee(NotificationId NotificationId, Guid TenantId, Canal Canal, int SegmentsSms, int SegmentsAchetes, DateTimeOffset OccurredAt) : IDomainEvent;
