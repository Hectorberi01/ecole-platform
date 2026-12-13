namespace VieScolaire.Application.Discipline.Queries.ListerSanctions;

/// <summary>Type : valeur de TypeSanctionDto.</summary>
public sealed record SanctionDto(Guid Id, Guid EleveId, Guid? IncidentId, string Type, int? DureeJours, DateOnly Debut, string Statut, string? MotifAnnulation);
