namespace Rh.Application.Temps.Queries.FeuillesHeures;

public sealed record FeuilleHeuresDto(Guid Id, Guid EmployeId, int Annee, int Mois, string Statut, string? MotifRejet, IReadOnlyList<LigneFeuilleDto> Lignes);
