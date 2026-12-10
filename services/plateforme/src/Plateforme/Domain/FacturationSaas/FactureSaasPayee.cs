using BuildingBlocks.Domain;

namespace Plateforme.Domain.FacturationSaas;

public sealed record FactureSaasPayee(FactureSaasId FactureSaasId, EcoleId EcoleId, DateTimeOffset OccurredAt) : IDomainEvent;
