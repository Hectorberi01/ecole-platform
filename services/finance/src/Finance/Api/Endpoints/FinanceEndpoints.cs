using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Finance.Api.Webhooks;
using Finance.Application;
using Finance.Application.Queries.GetCompteEleve;
using Finance.Application.Queries.Ping;

namespace Finance.Api.Endpoints;

public static class FinanceEndpoints
{
    /// <summary>Routes du service sous /api/finance/v1, webhooks des opérateurs compris.</summary>
    public static IEndpointRouteBuilder MapFinanceEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var api = endpoints.MapApiV1(FinanceModule.Name);
        api.MapGet("/ping", (ISender sender, CancellationToken ct) => sender.Send(new PingQuery(), ct)).Pour<PingQuery>();

        // Compte élève du parcours témoin (Scolarite -> Kafka -> Finance).
        api.MapGet("/comptes-eleves/{eleveId:guid}", (Guid eleveId, ISender sender, CancellationToken ct) => sender.Send(new GetCompteEleveQuery(eleveId), ct).Ok())
            .WithTags("Comptes")
            .Pour<GetCompteEleveQuery>();

        api.MapTarificationEndpoints();
        api.MapFacturationEndpoints();
        api.MapCaisseEndpoints();
        api.MapEncaissementEndpoints();
        api.MapDepensesEndpoints();
        api.MapRecouvrementEndpoints();
        api.MapMobileMoneyWebhooks();
        api.MapFedaPayWebhook();
        return endpoints;
    }
}
