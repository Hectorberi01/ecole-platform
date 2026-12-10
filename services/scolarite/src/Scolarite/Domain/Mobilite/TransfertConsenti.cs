using BuildingBlocks.Domain;

namespace Scolarite.Domain.Mobilite;

public sealed record TransfertConsenti(DemandeTransfertId DemandeTransfertId, bool Automatique, DateTimeOffset OccurredAt) : IDomainEvent;
