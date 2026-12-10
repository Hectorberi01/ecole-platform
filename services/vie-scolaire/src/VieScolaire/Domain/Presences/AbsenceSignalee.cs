using BuildingBlocks.Domain;
using VieScolaire.Domain.EmploiDuTemps;

namespace VieScolaire.Domain.Presences;

public sealed record AbsenceSignalee(AbsenceId AbsenceId, Guid EleveId, Guid ClasseId, SeanceId SeanceId, DateOnly Date, DateTimeOffset OccurredAt) : IDomainEvent;
