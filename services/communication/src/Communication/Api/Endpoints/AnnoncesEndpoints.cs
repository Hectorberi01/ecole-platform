using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Communication.Application.Annonces.Commands.DemanderRendezVous;
using Communication.Application.Annonces.Commands.PublierAnnonce;
using Communication.Application.Annonces.Commands.RepondreRendezVous;
using Communication.Application.Annonces.Queries.ListerAnnonces;
using Communication.Application.Annonces.Queries.ListerRendezVous;

namespace Communication.Api.Endpoints;

internal static class AnnoncesEndpoints
{
    public static void MapAnnoncesEndpoints(this RouteGroupBuilder api)
    {
        var annonces = api.SousDomaine("Annonces et rendez-vous");

        annonces.MapGet("/annonces", (ISender sender, CancellationToken ct) => sender.Send(new ListerAnnoncesQuery(), ct).Ok())
            .Pour<ListerAnnoncesQuery>();

        annonces.MapGet("/rendez-vous", (ISender sender, CancellationToken ct) => sender.Send(new ListerRendezVousQuery(), ct).Ok())
            .Pour<ListerRendezVousQuery>();

        annonces.MapPost("/annonces", (PublierAnnonceCommand body, ISender sender, CancellationToken ct) =>
                sender.Send(body, ct).Cree(id => $"/api/communication/v1/annonces/{id}"))
            .Pour<PublierAnnonceCommand>();

        annonces.MapPost("/rendez-vous", (DemanderRendezVousCommand body, ISender sender, CancellationToken ct) =>
                sender.Send(body, ct).Cree(id => $"/api/communication/v1/rendez-vous/{id}"))
            .Pour<DemanderRendezVousCommand>();

        annonces.MapPost("/rendez-vous/{id:guid}/reponse", (Guid id, ReponseRendezVousRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new RepondreRendezVousCommand(id, body.Accepte, body.Motif), ct).SansContenu())
            .Pour<RepondreRendezVousCommand>();
    }
}
