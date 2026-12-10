using BuildingBlocks.Domain;

namespace Administratif.Domain.Documents;

public sealed record DocumentAnnule(DocumentId DocumentId, string Numero, DateTimeOffset OccurredAt) : IDomainEvent;
