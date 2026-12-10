using BuildingBlocks.Domain;

namespace VieScolaire.Domain.Discipline;

public sealed record IncidentSignale(IncidentId IncidentId, int Gravite, int NombreEleves, DateOnly Date, DateTimeOffset OccurredAt) : IDomainEvent;
