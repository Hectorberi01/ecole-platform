using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Reporting.Application;
using Reporting.Application.Exports.Commands.PlanifierExport;
using Reporting.Application.Exports.Queries.TelechargerExport;
using Reporting.Application.Queries.Ping;
using Reporting.Application.Reconstructions;
using Reporting.Application.Tableaux.Queries.ComparerEcoles;
using Reporting.Application.Tableaux.Queries.StatistiquesMinistere;
using Reporting.Application.Tableaux.Queries.TableauDeBordFondateur;

namespace Reporting.Api.Endpoints;

public static class ReportingEndpoints
{
    /// <summary>Routes du service sous /api/reporting/v1. Le tableau de bord consolidé accepte plusieurs ecoleIds (fondateur, écoles de son groupe).</summary>
    public static IEndpointRouteBuilder MapReportingEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var api = endpoints.MapApiV1(ReportingModule.Name);
        api.MapGet("/ping", (ISender sender, CancellationToken ct) => sender.Send(new PingQuery(), ct)).Pour<PingQuery>();

        var tableaux = api.SousDomaine("Tableaux de bord");
        tableaux.MapGet("/tableau-de-bord", (Guid[]? ecoleIds, ISender sender, CancellationToken ct) => sender.Send(new TableauDeBordFondateurQuery(ecoleIds), ct).Ok())
            .Pour<TableauDeBordFondateurQuery>();
        tableaux.MapGet("/comparaison-ecoles", (ISender sender, CancellationToken ct) => sender.Send(new ComparerEcolesQuery(), ct).Ok())
            .Pour<ComparerEcolesQuery>();
        tableaux.MapGet("/statistiques-ministere", (ISender sender, CancellationToken ct) => sender.Send(new StatistiquesMinistereQuery(), ct).Ok())
            .Pour<StatistiquesMinistereQuery>();

        var exports = api.SousDomaine("Exports").MapGroup("/exports");
        exports.MapPost(string.Empty, (PlanifierExportCommand body, ISender sender, CancellationToken ct) =>
                sender.Send(body, ct).Cree(id => $"/api/reporting/v1/exports/{id}"))
            .Pour<PlanifierExportCommand>();
        exports.MapGet("/{id:guid}", (Guid id, ISender sender, CancellationToken ct) => sender.Send(new TelechargerExportQuery(id), ct).Fichier())
            .Pour<TelechargerExportQuery>();

        var reconstructions = api.SousDomaine("Administration").MapGroup("/reconstructions");
        reconstructions.MapPost(string.Empty, (ReconstruireProjectionsCommand body, ISender sender, CancellationToken ct) =>
                sender.Send(body, ct).Cree(id => $"/api/reporting/v1/reconstructions/{id}"))
            .Pour<ReconstruireProjectionsCommand>();
        reconstructions.MapGet("/{id:guid}", (Guid id, ISender sender, CancellationToken ct) => sender.Send(new ObtenirReconstructionQuery(id), ct).Ok())
            .Pour<ObtenirReconstructionQuery>();
        return endpoints;
    }
}
