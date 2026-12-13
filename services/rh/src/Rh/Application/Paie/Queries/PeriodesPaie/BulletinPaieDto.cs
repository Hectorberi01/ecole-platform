namespace Rh.Application.Paie.Queries.PeriodesPaie;

/// <summary>Montants en XOF ; Net = brut - retenues - avances.</summary>
public sealed record BulletinPaieDto(Guid EmployeId, long SalaireBase, IReadOnlyList<ElementPaieDto> Primes, IReadOnlyList<ElementPaieDto> Retenues, IReadOnlyList<AvancePaieDto> Avances, long Net);
