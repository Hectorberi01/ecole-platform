using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Microsoft.AspNetCore.Mvc;
using VieScolaire.Application.Presences.Commands.DeciderJustificatif;
using VieScolaire.Application.Presences.Commands.JustifierAbsence;
using VieScolaire.Application.Presences.Commands.SignalerRetard;
using VieScolaire.Application.Presences.Commands.ValiderAppel;
using VieScolaire.Application.Presences.Queries.AbsencesEleve;
using VieScolaire.Application.Presences.Queries.AbsentsDuJour;
using VieScolaire.Application.Presences.Queries.ListerAbsences;

namespace VieScolaire.Api.Endpoints;

internal static class PresencesEndpoints
{
    public static void MapPresencesEndpoints(this RouteGroupBuilder api)
    {
        var presences = api.SousDomaine("Présences");

        // Appel hors ligne rejoué : Idempotency-Key obligatoire.
        presences.MapPost("/seances/{id:guid}/appel", (Guid id, CleIdempotence cle, AppelRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new ValiderAppelCommand(cle.Valeur, body.SaisieLe, id, body.Presences), ct).SansContenu())
            .Pour<ValiderAppelCommand>();

        presences.MapPost("/retards", (SignalerRetardCommand body, ISender sender, CancellationToken ct) => sender.Send(body, ct).SansContenu())
            .Pour<SignalerRetardCommand>();

        // Multipart : champ motif, pièce jointe facultative (champ piece).
        presences.MapPost("/absences/{id:guid}/justificatifs", async (Guid id, [FromForm] string motif, IFormFile? piece, ISender sender, CancellationToken ct) =>
                {
                    await using var contenu = piece?.OpenReadStream();
                    return await sender.Send(new JustifierAbsenceCommand(id, motif, contenu, piece?.FileName), ct).SansContenu();
                })
            .DisableAntiforgery()
            .Pour<JustifierAbsenceCommand>();

        // Une absence a un seul justificatif en cours : il est désigné par l'absence.
        presences.MapPost("/absences/{id:guid}/justificatif/decision", (Guid id, DecisionRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new DeciderJustificatifCommand(id, body.Accepte, body.MotifRefus), ct).SansContenu())
            .Pour<DeciderJustificatifCommand>();

        presences.MapGet("/absences", (DateOnly? depuis, ISender sender, CancellationToken ct) => sender.Send(new ListerAbsencesQuery(depuis), ct).Ok())
            .Pour<ListerAbsencesQuery>();

        presences.MapGet("/eleves/{eleveId:guid}/absences", (Guid eleveId, ISender sender, CancellationToken ct) => sender.Send(new AbsencesEleveQuery(eleveId), ct).Ok())
            .Pour<AbsencesEleveQuery>();

        presences.MapGet("/absences/aujourd-hui", (ISender sender, CancellationToken ct) => sender.Send(new AbsentsDuJourQuery(), ct).Ok())
            .Pour<AbsentsDuJourQuery>();
    }
}
