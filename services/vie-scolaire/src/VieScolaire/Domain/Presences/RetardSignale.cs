using BuildingBlocks.Domain;
using VieScolaire.Domain.EmploiDuTemps;

namespace VieScolaire.Domain.Presences;

public sealed record RetardSignale(SeanceId SeanceId, Guid EleveId, Guid ClasseId, int Minutes, DateTimeOffset OccurredAt) : IDomainEvent;
