using BuildingBlocks.Domain;

namespace Communication.Domain.Annonces;

public sealed record RendezVousConfirme(RendezVousId RendezVousId, Guid Demandeur, Guid Interlocuteur, DateTimeOffset Debut, DateTimeOffset OccurredAt) : IDomainEvent;
