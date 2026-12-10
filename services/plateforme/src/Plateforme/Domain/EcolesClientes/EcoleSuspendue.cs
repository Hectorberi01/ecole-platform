using BuildingBlocks.Domain;

namespace Plateforme.Domain.EcolesClientes;

public sealed record EcoleSuspendue(EcoleId EcoleId, DateTimeOffset OccurredAt) : IDomainEvent;
