using BuildingBlocks.Domain;

namespace VieScolaire.Domain.EmploiDuTemps;

public sealed record SeanceEffectuee(SeanceId SeanceId, Guid ClasseId, Guid Enseignant, string Matiere, DateOnly Date, int DureeMinutes, DateTimeOffset OccurredAt) : IDomainEvent;
