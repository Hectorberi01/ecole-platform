using BuildingBlocks.Domain;

namespace Plateforme.Domain.EcolesClientes;

public sealed record EssaiDemarre(EcoleId EcoleId, DateOnly Fin, DateTimeOffset OccurredAt) : IDomainEvent;
