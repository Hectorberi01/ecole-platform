using BuildingBlocks.Domain;

namespace Finance.Domain.GrandLivre;

public sealed record EcritureEnregistree(EcritureComptableId EcritureId, DateOnly Date, Money Montant, string Reference, DateTimeOffset OccurredAt) : IDomainEvent;
