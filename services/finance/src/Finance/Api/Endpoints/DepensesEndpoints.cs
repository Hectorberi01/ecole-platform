using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Finance.Application.Depenses.Commands.EnregistrerDepense;
using Finance.Application.Depenses.Queries.ListerDepenses;

namespace Finance.Api.Endpoints;

internal static class DepensesEndpoints
{
    public static void MapDepensesEndpoints(this RouteGroupBuilder api)
    {
        api.SousDomaine("Dépenses").MapPost("/depenses", (EnregistrerDepenseCommand body, ISender sender, CancellationToken ct) =>
                sender.Send(body, ct).Cree(id => $"/api/finance/v1/depenses/{id}"))
            .Pour<EnregistrerDepenseCommand>();

        api.SousDomaine("Dépenses").MapGet("/depenses", (ISender sender, CancellationToken ct) => sender.Send(new ListerDepensesQuery(), ct).Ok())
            .Pour<ListerDepensesQuery>();
    }
}
