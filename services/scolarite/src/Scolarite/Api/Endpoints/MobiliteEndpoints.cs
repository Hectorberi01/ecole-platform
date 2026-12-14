using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Scolarite.Application.Mobilite.Commands.AccepterTransfert;
using Scolarite.Application.Mobilite.Commands.AnnulerTransfert;
using Scolarite.Application.Mobilite.Commands.ConsentirTransfert;
using Scolarite.Application.Mobilite.Commands.DemanderTransfert;
using Scolarite.Application.Mobilite.Commands.DiffererLiberation;
using Scolarite.Application.Mobilite.Commands.LibererEleve;
using Scolarite.Application.Mobilite.Commands.RefuserTransfert;
using Scolarite.Application.Mobilite.Queries.ListerEcolesAccueil;
using Scolarite.Application.Mobilite.Queries.ObtenirTransfert;
using Scolarite.Application.Mobilite.Queries.TransfertsEcole;
using Scolarite.Application.Mobilite.Queries.TransfertsEleve;

namespace Scolarite.Api.Endpoints;

/// <summary>Seules routes lues par deux écoles : les handlers vérifient que l'école du jeton est l'origine ou l'accueil.</summary>
internal static class MobiliteEndpoints
{
    public static void MapMobiliteEndpoints(this RouteGroupBuilder api)
    {
        var transferts = api.SousDomaine("Transferts").MapGroup("/transferts");

        transferts.MapPost(string.Empty, (DemanderTransfertCommand body, ISender sender, CancellationToken ct) =>
                sender.Send(body, ct).Cree(id => $"/api/scolarite/v1/transferts/{id}"))
            .Pour<DemanderTransfertCommand>();

        transferts.MapGet(string.Empty, (Guid eleveId, ISender sender, CancellationToken ct) => sender.Send(new TransfertsEleveQuery(eleveId), ct).Ok())
            .Pour<TransfertsEleveQuery>();

        transferts.MapGet("/ecole", (ISender sender, CancellationToken ct) => sender.Send(new TransfertsEcoleQuery(), ct).Ok())
            .Pour<TransfertsEcoleQuery>();

        transferts.MapGet("/ecoles", (ISender sender, CancellationToken ct) => sender.Send(new ListerEcolesAccueilQuery(), ct).Ok())
            .Pour<ListerEcolesAccueilQuery>();

        transferts.MapPost("/{id:guid}/annulation", (Guid id, MotifRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new AnnulerTransfertCommand(id, body.Motif), ct).SansContenu())
            .Pour<AnnulerTransfertCommand>();

        transferts.MapGet("/{id:guid}", (Guid id, ISender sender, CancellationToken ct) => sender.Send(new ObtenirTransfertQuery(id), ct).Ok())
            .Pour<ObtenirTransfertQuery>();

        transferts.MapPost("/{id:guid}/consentement", (Guid id, CodeRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new ConsentirTransfertCommand(id, body.Code), ct).SansContenu())
            .Pour<ConsentirTransfertCommand>();

        transferts.MapPost("/{id:guid}/acceptation", (Guid id, AcceptationRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new AccepterTransfertCommand(id, body.ClasseId), ct).SansContenu())
            .Pour<AccepterTransfertCommand>();

        transferts.MapPost("/{id:guid}/refus", (Guid id, MotifRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new RefuserTransfertCommand(id, body.Motif), ct).SansContenu())
            .Pour<RefuserTransfertCommand>();

        transferts.MapPost("/{id:guid}/liberation", (Guid id, ISender sender, CancellationToken ct) => sender.Send(new LibererEleveCommand(id), ct).SansContenu())
            .Pour<LibererEleveCommand>();

        transferts.MapPost("/{id:guid}/report", (Guid id, MotifRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new DiffererLiberationCommand(id, body.Motif), ct).SansContenu())
            .Pour<DiffererLiberationCommand>();
    }
}
