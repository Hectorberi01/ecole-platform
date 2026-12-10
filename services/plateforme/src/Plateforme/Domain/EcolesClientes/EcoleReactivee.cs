using BuildingBlocks.Domain;

namespace Plateforme.Domain.EcolesClientes;

public sealed record EcoleReactivee(EcoleId EcoleId, DateTimeOffset OccurredAt) : IDomainEvent;
