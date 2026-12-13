namespace VieScolaire.Application.Discipline.Queries.ListerIncidents;

/// <summary>Gravité de 1 à 4.</summary>
public sealed record IncidentDto(Guid Id, DateOnly Date, string Description, int Gravite, IReadOnlyList<Guid> Eleves);
