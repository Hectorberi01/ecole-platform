using BuildingBlocks.Domain;
using Scolarite.Domain.Eleves;

namespace Scolarite.Domain.Familles;

/// <summary>Levé par l'élève quand un tuteur lui est détaché.</summary>
public sealed record TuteurDetache(EleveId EleveId, TuteurId TuteurId, DateTimeOffset OccurredAt) : IDomainEvent;
