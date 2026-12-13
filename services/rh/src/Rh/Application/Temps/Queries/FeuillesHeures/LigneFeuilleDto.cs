namespace Rh.Application.Temps.Queries.FeuillesHeures;

public sealed record LigneFeuilleDto(DateOnly Date, Guid ClasseId, int Minutes);
