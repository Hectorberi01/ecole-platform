using BuildingBlocks.Domain;

namespace Scolarite.Domain.Mobilite;

public sealed record TransfertAnnule(DemandeTransfertId DemandeTransfertId, string Motif, DateTimeOffset OccurredAt) : IDomainEvent;
