namespace Communication.Infrastructure.Envois;

internal sealed record EnvoiReserve(Guid NotificationId, Guid TenantId, int Tentatives);
