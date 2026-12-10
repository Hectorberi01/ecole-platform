using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Identite.Application.Ecoles.Commands.ModifierParametresEcole;

namespace Identite.Api.Endpoints;

internal static class EcolesEndpoints
{
    public static void MapEcolesEndpoints(this RouteGroupBuilder api)
    {
        var ecoles = api.SousDomaine("Écoles");

        ecoles.MapPut("/parametres-ecole", (ModifierParametresEcoleCommand body, ISender sender, CancellationToken ct) => sender.Send(body, ct).SansContenu())
            .Pour<ModifierParametresEcoleCommand>();
    }
}
