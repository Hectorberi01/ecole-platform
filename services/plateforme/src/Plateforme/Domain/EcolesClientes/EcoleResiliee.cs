using BuildingBlocks.Domain;

namespace Plateforme.Domain.EcolesClientes;

public sealed record EcoleResiliee(EcoleId EcoleId, DateTimeOffset OccurredAt) : IDomainEvent;
