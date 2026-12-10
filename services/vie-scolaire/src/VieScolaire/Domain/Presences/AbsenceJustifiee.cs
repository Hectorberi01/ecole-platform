using BuildingBlocks.Domain;

namespace VieScolaire.Domain.Presences;

public sealed record AbsenceJustifiee(AbsenceId AbsenceId, Guid EleveId, Guid Classe, DateOnly Date, DateTimeOffset OccurredAt) : IDomainEvent;
