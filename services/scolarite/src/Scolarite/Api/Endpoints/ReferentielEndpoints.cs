using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Scolarite.Application.Referentiel.Commands.CloturerAnneeScolaire;
using Scolarite.Application.Referentiel.Commands.CreerClasse;
using Scolarite.Application.Referentiel.Commands.OuvrirAnneeScolaire;
using Scolarite.Application.Referentiel.Queries.ListerClasses;

namespace Scolarite.Api.Endpoints;

internal static class ReferentielEndpoints
{
    public static void MapReferentielEndpoints(this RouteGroupBuilder api)
    {
        var referentiel = api.SousDomaine("Référentiel");

        referentiel.MapPost("/annees-scolaires", (OuvrirAnneeScolaireCommand body, ISender sender, CancellationToken ct) =>
                sender.Send(body, ct).Cree(id => $"/api/scolarite/v1/annees-scolaires/{id}"))
            .Pour<OuvrirAnneeScolaireCommand>();

        referentiel.MapPost("/annees-scolaires/{id:guid}/cloture", (Guid id, ISender sender, CancellationToken ct) =>
                sender.Send(new CloturerAnneeScolaireCommand(id), ct).SansContenu())
            .Pour<CloturerAnneeScolaireCommand>();

        referentiel.MapPost("/classes", (CreerClasseCommand body, ISender sender, CancellationToken ct) =>
                sender.Send(body, ct).Cree(id => $"/api/scolarite/v1/classes/{id}"))
            .Pour<CreerClasseCommand>();

        referentiel.MapGet("/classes", (Guid? anneeScolaireId, ISender sender, CancellationToken ct) =>
                sender.Send(new ListerClassesQuery(anneeScolaireId), ct).Ok())
            .Pour<ListerClassesQuery>();
    }
}
