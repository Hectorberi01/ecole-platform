using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Identite.Application.Ecoles.Commands.ModifierParametresEcole;
using Identite.Application.Ecoles.Queries.ParametresEcole;

namespace Identite.Api.Endpoints;

internal static class EcolesEndpoints
{
    public static void MapEcolesEndpoints(this RouteGroupBuilder api)
    {
        var ecoles = api.SousDomaine("Écoles");

        ecoles.MapGet("/parametres-ecole", (ISender sender, CancellationToken ct) => sender.Send(new ParametresEcoleQuery(), ct).Ok())
            .Pour<ParametresEcoleQuery>();

        ecoles.MapPut("/parametres-ecole", (ModifierParametresEcoleCommand body, ISender sender, CancellationToken ct) => sender.Send(body, ct).SansContenu())
            .Pour<ModifierParametresEcoleCommand>();
    }
}
