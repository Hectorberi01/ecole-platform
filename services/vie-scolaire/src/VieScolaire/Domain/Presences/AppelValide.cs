using BuildingBlocks.Domain;
using VieScolaire.Domain.EmploiDuTemps;

namespace VieScolaire.Domain.Presences;

public sealed record AppelValide(SeanceId SeanceId, Guid ClasseId, DateOnly Date, int Presents, int Absents, int Retards, DateTimeOffset OccurredAt) : IDomainEvent;
