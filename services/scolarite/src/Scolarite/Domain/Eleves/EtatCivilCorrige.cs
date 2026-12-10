using BuildingBlocks.Domain;

namespace Scolarite.Domain.Eleves;

public sealed record EtatCivilCorrige(EleveId EleveId, string Nom, string Prenoms, DateTimeOffset OccurredAt) : IDomainEvent;
