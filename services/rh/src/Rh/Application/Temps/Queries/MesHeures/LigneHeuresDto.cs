namespace Rh.Application.Temps.Queries.MesHeures;

public sealed record LigneHeuresDto(DateOnly Date, Guid ClasseId, int Minutes);
