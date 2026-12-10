namespace Reporting.Application.Tableaux.Queries.StatistiquesMinistere;

public sealed record ClasseStatistiquesDto(Guid ClasseId, int Effectif, int Nouveaux, int Reinscrits, int ArrivesParTransfert, int PartisParTransfert);
