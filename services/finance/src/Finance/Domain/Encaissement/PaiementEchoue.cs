using BuildingBlocks.Domain;

namespace Finance.Domain.Encaissement;

public sealed record PaiementEchoue(PaiementId PaiementId, Guid EleveId, string Raison, DateTimeOffset OccurredAt) : IDomainEvent;
