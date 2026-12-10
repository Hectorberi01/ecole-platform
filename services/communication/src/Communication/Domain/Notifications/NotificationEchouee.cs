using BuildingBlocks.Domain;

namespace Communication.Domain.Notifications;

public sealed record NotificationEchouee(NotificationId NotificationId, Guid TenantId, string Raison, DateTimeOffset OccurredAt) : IDomainEvent;
