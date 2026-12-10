using BuildingBlocks.Domain;

namespace Scolarite.Domain.Mobilite;

public sealed record TransfertDiffere(DemandeTransfertId DemandeTransfertId, string Motif, DateTimeOffset OccurredAt) : IDomainEvent;
