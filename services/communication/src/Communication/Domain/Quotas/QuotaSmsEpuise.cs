using BuildingBlocks.Domain;

namespace Communication.Domain.Quotas;

public sealed record QuotaSmsEpuise(QuotaSmsId QuotaSmsId, Guid TenantId, DateTimeOffset OccurredAt) : IDomainEvent;
