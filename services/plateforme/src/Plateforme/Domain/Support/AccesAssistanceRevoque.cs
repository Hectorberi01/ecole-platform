using BuildingBlocks.Domain;

namespace Plateforme.Domain.Support;

public sealed record AccesAssistanceRevoque(AccesAssistanceId AccesAssistanceId, EcoleId EcoleId, DateTimeOffset OccurredAt) : IDomainEvent;
