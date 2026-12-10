using BuildingBlocks.Domain;

namespace Plateforme.Domain.Support;

public sealed record AccesAssistanceAccorde(AccesAssistanceId AccesAssistanceId, EcoleId EcoleId, Guid Agent, DateTimeOffset Debut, DateTimeOffset Fin, DateTimeOffset OccurredAt) : IDomainEvent;
