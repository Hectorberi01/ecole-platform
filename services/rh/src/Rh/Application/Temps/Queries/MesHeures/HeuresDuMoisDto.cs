namespace Rh.Application.Temps.Queries.MesHeures;

public sealed record HeuresDuMoisDto(int Annee, int Mois, string Statut, int TotalMinutes, IReadOnlyList<LigneHeuresDto> Lignes);
