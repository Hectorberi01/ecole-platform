using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Plateforme.Application.Abonnements.Commands.ActiverAbonnement;
using Plateforme.Application.Abonnements.Commands.CreerOffre;
using Plateforme.Application.Abonnements.Commands.SuspendreAbonnement;
using Plateforme.Application.Abonnements.Queries.ListerOffres;
using Plateforme.Application.Echanges;
using Plateforme.Application.EcolesClientes.Commands.CreerEcoleCliente;
using Plateforme.Application.EcolesClientes.Commands.DemarrerEssai;
using Plateforme.Application.EcolesClientes.Queries.ListerEcolesClientes;

namespace Plateforme.Api.Endpoints;

internal static class EcolesClientesEndpoints
{
    public static void MapEcolesClientesEndpoints(this RouteGroupBuilder api)
    {
        var ecoles = api.SousDomaine("Écoles clientes").MapGroup("/ecoles-clientes");

        ecoles.MapPost(string.Empty, (CreerEcoleClienteCommand body, ISender sender, CancellationToken ct) =>
                sender.Send(body, ct).Cree(id => $"/api/plateforme/v1/ecoles-clientes/{id}"))
            .Pour<CreerEcoleClienteCommand>();

        ecoles.MapGet(string.Empty, ([AsParameters] PageDemandee page, StatutEcoleClienteDto? statut, string? q, ISender sender, CancellationToken ct) =>
                sender.Send(new ListerEcolesClientesQuery(page.Pagination, statut, q), ct).Pagine())
            .Pour<ListerEcolesClientesQuery>();

        ecoles.MapPost("/{id:guid}/essai", (Guid id, EssaiRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new DemarrerEssaiCommand(id, body.Jours), ct).SansContenu())
            .Pour<DemarrerEssaiCommand>();

        ecoles.MapPost("/{id:guid}/abonnement/activation", (Guid id, ActivationRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new ActiverAbonnementCommand(id, body.OffreId, body.Debut), ct).Ok())
            .Pour<ActiverAbonnementCommand>();

        ecoles.MapPost("/{id:guid}/abonnement/suspension", (Guid id, MotifRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new SuspendreAbonnementCommand(id, body.Motif), ct).SansContenu())
            .Pour<SuspendreAbonnementCommand>();

        var offres = api.SousDomaine("Offres").MapGroup("/offres");

        offres.MapPost(string.Empty, (CreerOffreCommand body, ISender sender, CancellationToken ct) =>
                sender.Send(body, ct).Cree(id => $"/api/plateforme/v1/offres/{id}"))
            .Pour<CreerOffreCommand>();

        offres.MapGet(string.Empty, (ISender sender, CancellationToken ct) => sender.Send(new ListerOffresQuery(), ct).Ok())
            .Pour<ListerOffresQuery>();
    }
}
