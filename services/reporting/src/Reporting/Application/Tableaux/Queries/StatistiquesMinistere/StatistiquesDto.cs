namespace Reporting.Application.Tableaux.Queries.StatistiquesMinistere;

public sealed record StatistiquesDto(int Effectif, decimal TauxReussite, decimal TauxAbsenteisme, IReadOnlyList<ClasseStatistiquesDto> Classes);
