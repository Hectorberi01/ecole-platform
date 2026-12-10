using BuildingBlocks.Domain;

namespace Finance.Domain.Facturation;

public sealed record EcheancierCree(EcheancierId EcheancierId, Guid EleveId, Guid AnneeScolaireId, Money Total, int NombreEcheances, DateTimeOffset OccurredAt) : IDomainEvent;
