namespace Rh.Application.Paie.Queries.PeriodesPaie;

public sealed record PeriodePaieDto(Guid Id, int Annee, int Mois, string Statut, IReadOnlyList<BulletinPaieDto> Bulletins);
