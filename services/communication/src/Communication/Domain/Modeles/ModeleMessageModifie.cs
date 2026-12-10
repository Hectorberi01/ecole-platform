using BuildingBlocks.Domain;

namespace Communication.Domain.Modeles;

public sealed record ModeleMessageModifie(ModeleMessageId ModeleMessageId, EvenementDeclencheur Evenement, Langue Langue, int Version, DateTimeOffset OccurredAt) : IDomainEvent;
