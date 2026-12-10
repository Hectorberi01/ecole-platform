using BuildingBlocks.Domain;

namespace VieScolaire.Domain.Presences;

/// <summary>L'absence relevée à l'appel est retirée : l'élève est arrivé en retard.</summary>
public sealed record AbsenceConvertieEnRetard(AbsenceId AbsenceId, Guid EleveId, DateTimeOffset OccurredAt) : IDomainEvent;
