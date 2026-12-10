using BuildingBlocks.Domain;
using Scolarite.Domain.Eleves;

namespace Scolarite.Domain.Familles;

/// <summary>Levé par l'élève quand un tuteur lui est rattaché.</summary>
public sealed record TuteurRattache(EleveId EleveId, TuteurId TuteurId, LienFamilial Lien, DateTimeOffset OccurredAt) : IDomainEvent;
