using BuildingBlocks.Domain;

namespace Scolarite.Domain.Mobilite;

public sealed record EleveLibere(DemandeTransfertId DemandeTransfertId, EcoleId EcoleOrigine, bool Automatique, DateTimeOffset OccurredAt) : IDomainEvent;
