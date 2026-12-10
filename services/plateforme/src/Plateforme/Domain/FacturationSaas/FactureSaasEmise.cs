using BuildingBlocks.Domain;

namespace Plateforme.Domain.FacturationSaas;

public sealed record FactureSaasEmise(FactureSaasId FactureSaasId, EcoleId EcoleId, string Numero, Money Montant, DateOnly Echeance, DateTimeOffset OccurredAt) : IDomainEvent;
