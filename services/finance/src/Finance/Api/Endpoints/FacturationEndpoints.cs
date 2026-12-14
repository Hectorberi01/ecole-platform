using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Finance.Application.Facturation.Commands.AccorderReduction;
using Finance.Application.Facturation.Commands.ChoisirFraisFacultatifs;
using Finance.Application.Facturation.Queries.ImpayesParClasse;
using Finance.Application.Facturation.Queries.ListerEcheances;
using Finance.Application.Facturation.Queries.ObtenirSoldeEleve;

namespace Finance.Api.Endpoints;

internal static class FacturationEndpoints
{
    public static void MapFacturationEndpoints(this RouteGroupBuilder api)
    {
        var facturation = api.SousDomaine("Facturation");

        facturation.MapGet("/echeances", (ISender sender, CancellationToken ct) => sender.Send(new ListerEcheancesQuery(), ct).Ok())
            .Pour<ListerEcheancesQuery>();

        facturation.MapPost("/echeanciers/{id:guid}/reductions", (Guid id, ReductionRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new AccorderReductionCommand(id, body.Type, body.Montant, body.Motif), ct).SansContenu())
            .Pour<AccorderReductionCommand>();

        facturation.MapPut("/echeanciers/{id:guid}/frais-facultatifs", (Guid id, FraisFacultatifsRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new ChoisirFraisFacultatifsCommand(id, body.ClasseId, body.Types), ct).SansContenu())
            .Pour<ChoisirFraisFacultatifsCommand>();

        facturation.MapGet("/eleves/{eleveId:guid}/solde", (Guid eleveId, ISender sender, CancellationToken ct) => sender.Send(new ObtenirSoldeEleveQuery(eleveId), ct).Ok())
            .Pour<ObtenirSoldeEleveQuery>();

        facturation.MapGet("/impayes", (Guid? classeId, ISender sender, CancellationToken ct) => sender.Send(new ImpayesParClasseQuery(classeId), ct).Ok())
            .Pour<ImpayesParClasseQuery>();
    }
}
