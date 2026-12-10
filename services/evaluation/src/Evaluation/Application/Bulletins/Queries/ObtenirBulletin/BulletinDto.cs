namespace Evaluation.Application.Bulletins.Queries.ObtenirBulletin;

/// <summary>Moyenne sur 20 ; rang sur l'effectif de la classe.</summary>
public sealed record BulletinDto(Guid Id, Guid EleveId, Guid ClasseId, Guid PeriodeId, string Statut, decimal? MoyenneGenerale, int? Rang, int? Effectif, string? Appreciation, bool PdfDisponible);
