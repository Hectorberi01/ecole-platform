using BuildingBlocks.Domain;

namespace Administratif.Domain.Documents;

public sealed record DocumentDelivre(DocumentId DocumentId, Guid EleveId, TypeDocument Type, string Numero, DateTimeOffset OccurredAt) : IDomainEvent;
