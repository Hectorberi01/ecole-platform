using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Identite.Application.Ecoles.Commands.ChangerLogoEcole;
using Identite.Application.Ecoles.Commands.ModifierCoordonneesEcole;
using Identite.Application.Ecoles.Commands.ModifierParametresEcole;
using Identite.Application.Ecoles.Queries.LogoEcole;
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

        ecoles.MapPut("/coordonnees-ecole", (ModifierCoordonneesEcoleCommand body, ISender sender, CancellationToken ct) => sender.Send(body, ct).SansContenu())
            .Pour<ModifierCoordonneesEcoleCommand>();

        // Logo : multipart (champ « logo »), image servie à part.
        ecoles.MapPut("/logo-ecole", async (IFormFile logo, ISender sender, CancellationToken ct) =>
                {
                    await using var contenu = logo.OpenReadStream();
                    return await sender.Send(new ChangerLogoEcoleCommand(contenu, logo.FileName), ct).SansContenu();
                })
            .DisableAntiforgery()
            .Pour<ChangerLogoEcoleCommand>();

        ecoles.MapGet("/logo-ecole", (ISender sender, CancellationToken ct) => sender.Send(new LogoEcoleQuery(), ct).Fichier())
            .Pour<LogoEcoleQuery>();
    }
}
