using BuildingBlocks.Domain;

namespace Plateforme.Domain.FacturationSaas;

public sealed record FactureSaasEnRetard(FactureSaasId FactureSaasId, EcoleId EcoleId, Money ResteDu, DateTimeOffset OccurredAt) : IDomainEvent;
