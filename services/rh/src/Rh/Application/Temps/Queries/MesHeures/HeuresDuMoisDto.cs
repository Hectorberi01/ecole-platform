namespace Rh.Application.Temps.Queries.MesHeures;

/// <summary>MotifRejet : feuille renvoyée en brouillon par la direction.</summary>
public sealed record HeuresDuMoisDto(int Annee, int Mois, string Statut, int TotalMinutes, IReadOnlyList<LigneHeuresDto> Lignes, string? MotifRejet = null);
