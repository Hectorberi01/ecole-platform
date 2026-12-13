using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Scolarite.Application.Inscriptions.Commands.AnnulerInscription;
using Scolarite.Application.Inscriptions.Commands.DemanderInscription;
using Scolarite.Application.Inscriptions.Commands.ValiderInscription;
using Scolarite.Application.Inscriptions.Queries.ListerInscriptions;

namespace Scolarite.Api.Endpoints;

internal static class InscriptionsEndpoints
{
    public static void MapInscriptionsEndpoints(this RouteGroupBuilder api)
    {
        var inscriptions = api.SousDomaine("Inscriptions").MapGroup("/inscriptions");

        inscriptions.MapGet(string.Empty, (Guid? anneeScolaireId, ISender sender, CancellationToken ct) => sender.Send(new ListerInscriptionsQuery(anneeScolaireId), ct).Ok())
            .Pour<ListerInscriptionsQuery>();

        inscriptions.MapPost(string.Empty, (DemanderInscriptionCommand body, ISender sender, CancellationToken ct) =>
                sender.Send(body, ct).Cree(id => $"/api/scolarite/v1/inscriptions/{id}"))
            .Pour<DemanderInscriptionCommand>();

        // Dispense ou paiement constaté hors Finance : la direction valide sans attendre FraisInscriptionPayes.
        inscriptions.MapPost("/{id:guid}/validation", (Guid id, ISender sender, CancellationToken ct) =>
                sender.Send(new ValiderInscriptionCommand(id), ct).SansContenu())
            .Pour<ValiderInscriptionCommand>();

        inscriptions.MapPost("/{id:guid}/annulation", (Guid id, MotifRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new AnnulerInscriptionCommand(id, body.Motif), ct).SansContenu())
            .Pour<AnnulerInscriptionCommand>();
    }
}
