using BuildingBlocks.Domain;

namespace Finance.Domain.Caisse;

public sealed record CaisseCloturee(SessionDeCaisseId SessionId, string Poste, Money Attendu, Money Compte, Money Ecart, DateTimeOffset OccurredAt) : IDomainEvent;
