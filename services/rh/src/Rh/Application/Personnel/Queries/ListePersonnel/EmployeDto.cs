namespace Rh.Application.Personnel.Queries.ListePersonnel;

public sealed record EmployeDto(Guid Id, string Nom, string Prenoms, IReadOnlyList<string> Postes, string? Contrat, DateOnly DateEmbauche, bool Actif);
