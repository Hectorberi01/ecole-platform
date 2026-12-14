using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Administratif.Application.Examens.Commands.CloreListeCandidats;
using Administratif.Application.Examens.Commands.EnregistrerResultats;
using Administratif.Application.Examens.Commands.InscrireCandidat;
using Administratif.Application.Examens.Commands.OuvrirSessionExamen;
using Administratif.Application.Examens.Commands.RetirerCandidat;
using Administratif.Application.Examens.Queries.ListeCandidats;
using Administratif.Application.Examens.Queries.SessionsExamen;

namespace Administratif.Api.Endpoints;

internal static class ExamensEndpoints
{
    public static void MapExamensEndpoints(this RouteGroupBuilder api)
    {
        var examens = api.SousDomaine("Examens");

        examens.MapPost("/sessions-examen", (OuvrirSessionExamenCommand body, ISender sender, CancellationToken ct) =>
                sender.Send(body, ct).Cree(id => $"/api/administratif/v1/sessions-examen/{id}"))
            .Pour<OuvrirSessionExamenCommand>();

        examens.MapPost("/sessions-examen/{id:guid}/candidatures", (Guid id, CandidatureRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new InscrireCandidatCommand(id, body.EleveId, body.Niveau, body.Serie), ct).Cree(candidature => $"/api/administratif/v1/candidatures/{candidature}"))
            .Pour<InscrireCandidatCommand>();

        examens.MapDelete("/candidatures/{id:guid}", (Guid id, ISender sender, CancellationToken ct) => sender.Send(new RetirerCandidatCommand(id), ct).SansContenu())
            .Pour<RetirerCandidatCommand>();

        // Ajout au cahier : la clôture de la liste inscrit les candidats (préalable aux résultats).
        examens.MapPost("/sessions-examen/{id:guid}/cloture", (Guid id, ISender sender, CancellationToken ct) => sender.Send(new CloreListeCandidatsCommand(id), ct).SansContenu())
            .Pour<CloreListeCandidatsCommand>();

        examens.MapPut("/sessions-examen/{id:guid}/resultats", (Guid id, ResultatsRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new EnregistrerResultatsCommand(id, body.Resultats), ct).Ok())
            .Pour<EnregistrerResultatsCommand>();

        examens.MapGet("/sessions-examen/{id:guid}/candidats", (Guid id, ISender sender, CancellationToken ct) => sender.Send(new ListeCandidatsQuery(id), ct).Ok())
            .Pour<ListeCandidatsQuery>();

        examens.MapGet("/sessions-examen", (ISender sender, CancellationToken ct) => sender.Send(new SessionsExamenQuery(), ct).Ok())
            .Pour<SessionsExamenQuery>();
    }
}
