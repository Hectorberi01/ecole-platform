using BuildingBlocks.Domain;

namespace Finance.Domain.Caisse;

public sealed record CaisseOuverte(SessionDeCaisseId SessionId, string Poste, Guid Caissier, Money FondInitial, DateTimeOffset OccurredAt) : IDomainEvent;
