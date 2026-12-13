namespace Rh.Application.Temps.Queries.ListeConges;

public sealed record CongeDto(Guid Id, Guid EmployeId, string Type, DateOnly Debut, DateOnly Fin, string Statut);
