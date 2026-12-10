using BuildingBlocks.Domain;

namespace VieScolaire.Domain.EmploiDuTemps;

public sealed record SeanceAnnulee(SeanceId SeanceId, Guid ClasseId, DateOnly Date, DateTimeOffset OccurredAt) : IDomainEvent;
