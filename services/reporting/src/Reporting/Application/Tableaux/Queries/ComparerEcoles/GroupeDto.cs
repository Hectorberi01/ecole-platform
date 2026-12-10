using Reporting.Application.Indicateurs;

namespace Reporting.Application.Tableaux.Queries.ComparerEcoles;

public sealed record GroupeDto(long Encaisse, long Attendu, decimal TauxRecouvrement, long Impayes, int Effectif, long MasseSalariale, IReadOnlyList<IndicateursDto> Ecoles);
