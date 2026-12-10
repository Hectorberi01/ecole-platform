using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Plateforme.Application.CreditsSms.Commands.AcheterPackSms;
using Plateforme.Application.FacturationSaas.Commands.EnregistrerPaiementFactureSaas;
using Plateforme.Application.FacturationSaas.Queries.ObtenirConsommation;
using Plateforme.Application.FacturationSaas.Queries.TelechargerFactureSaas;

namespace Plateforme.Api.Endpoints;

internal static class FacturationEndpoints
{
    public static void MapFacturationEndpoints(this RouteGroupBuilder api)
    {
        var facturation = api.SousDomaine("Facturation");

        facturation.MapPost("/factures/{id:guid}/paiements", (Guid id, PaiementRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new EnregistrerPaiementFactureSaasCommand(id, body.Montant), ct).SansContenu())
            .Pour<EnregistrerPaiementFactureSaasCommand>();

        // Facture de l'école en PDF (Accept: application/pdf).
        facturation.MapGet("/factures/{id:guid}", (Guid id, ISender sender, CancellationToken ct) =>
                sender.Send(new TelechargerFactureSaasQuery(id), ct).Fichier())
            .Pour<TelechargerFactureSaasQuery>();

        facturation.MapPost("/credits-sms/achats", (AcheterPackSmsCommand body, ISender sender, CancellationToken ct) => sender.Send(body, ct).SansContenu())
            .Pour<AcheterPackSmsCommand>();

        facturation.MapGet("/consommation", (ISender sender, CancellationToken ct) => sender.Send(new ObtenirConsommationQuery(), ct).Ok())
            .Pour<ObtenirConsommationQuery>();
    }
}
