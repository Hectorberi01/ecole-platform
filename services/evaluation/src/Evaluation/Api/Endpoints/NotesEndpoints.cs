using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Evaluation.Application.Notes.Commands.ApprouverModificationNote;
using Evaluation.Application.Notes.Commands.CreerEvaluation;
using Evaluation.Application.Notes.Commands.DemanderModificationNote;
using Evaluation.Application.Notes.Commands.PublierNotes;
using Evaluation.Application.Notes.Commands.SaisirNotes;
using Evaluation.Application.Notes.Queries.ListerDemandesModification;
using Evaluation.Application.Notes.Queries.ListerEvaluations;
using Evaluation.Application.Notes.Queries.ObtenirNotesEleve;
using Evaluation.Application.Notes.Queries.SuiviSaisieNotes;

namespace Evaluation.Api.Endpoints;

internal static class NotesEndpoints
{
    public static void MapNotesEndpoints(this RouteGroupBuilder api)
    {
        var notes = api.SousDomaine("Notes");

        notes.MapGet("/evaluations", (Guid? periodeId, Guid? classeId, ISender sender, CancellationToken ct) => sender.Send(new ListerEvaluationsQuery(periodeId, classeId), ct).Ok())
            .Pour<ListerEvaluationsQuery>();

        notes.MapGet("/demandes-modification", (ISender sender, CancellationToken ct) => sender.Send(new ListerDemandesModificationQuery(), ct).Ok())
            .Pour<ListerDemandesModificationQuery>();

        notes.MapPost("/evaluations", (CreerEvaluationCommand body, ISender sender, CancellationToken ct) =>
                sender.Send(body, ct).Cree(id => $"/api/evaluation/v1/evaluations/{id}"))
            .Pour<CreerEvaluationCommand>();

        // Saisie hors ligne rejouée : Idempotency-Key obligatoire, appliquée une seule fois.
        notes.MapPut("/evaluations/{id:guid}/notes", (Guid id, CleIdempotence cle, SaisieNotesRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new SaisirNotesCommand(cle.Valeur, body.SaisieLe, id, body.Notes), ct).SansContenu())
            .Pour<SaisirNotesCommand>();

        notes.MapPost("/evaluations/{id:guid}/publication", (Guid id, ISender sender, CancellationToken ct) => sender.Send(new PublierNotesCommand(id), ct).SansContenu())
            .Pour<PublierNotesCommand>();

        // Une note n'a pas d'identifiant propre : elle est désignée par l'évaluation et l'élève.
        notes.MapPost("/evaluations/{id:guid}/notes/{eleveId:guid}/demandes-modification", (Guid id, Guid eleveId, ModificationRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new DemanderModificationNoteCommand(id, eleveId, body.NouvelleValeur, body.Motif), ct)
                    .Cree(demande => $"/api/evaluation/v1/demandes-modification/{demande}"))
            .Pour<DemanderModificationNoteCommand>();

        notes.MapPost("/demandes-modification/{id:guid}/approbation", (Guid id, ApprobationRequete? body, ISender sender, CancellationToken ct) =>
                sender.Send(new ApprouverModificationNoteCommand(id, body?.Approuvee ?? true), ct).SansContenu())
            .Pour<ApprouverModificationNoteCommand>();

        notes.MapGet("/eleves/{eleveId:guid}/notes", (Guid eleveId, Guid? periodeId, ISender sender, CancellationToken ct) =>
                sender.Send(new ObtenirNotesEleveQuery(eleveId, periodeId), ct).Ok())
            .Pour<ObtenirNotesEleveQuery>();

        notes.MapGet("/suivi-saisie", (Guid classeId, Guid periodeId, ISender sender, CancellationToken ct) =>
                sender.Send(new SuiviSaisieNotesQuery(classeId, periodeId), ct).Ok())
            .Pour<SuiviSaisieNotesQuery>();
    }
}
