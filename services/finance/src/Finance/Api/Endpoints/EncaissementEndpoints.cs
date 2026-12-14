using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Finance.Application.Encaissement.Commands.AnnulerRecu;
using Finance.Application.Encaissement.Commands.EncaisserEspeces;
using Finance.Application.Encaissement.Commands.InitierPaiementMobileMoney;
using Finance.Application.Encaissement.Commands.RapprocherMobileMoney;
using Finance.Application.Encaissement.Commands.ReglerMoyensPaiement;
using Finance.Application.Encaissement.Queries.ListerRecus;
using Finance.Application.Encaissement.Queries.MoyensPaiement;
using Finance.Application.Encaissement.Queries.ObtenirPaiement;
using Finance.Application.Encaissement.Queries.RecusEleve;
using Finance.Application.Encaissement.Queries.VerifierRecu;

namespace Finance.Api.Endpoints;

internal static class EncaissementEndpoints
{
    public static void MapEncaissementEndpoints(this RouteGroupBuilder api)
    {
        var encaissement = api.SousDomaine("Encaissement");

        encaissement.MapGet("/recus", (DateOnly? depuis, ISender sender, CancellationToken ct) => sender.Send(new ListerRecusQuery(depuis), ct).Ok())
            .Pour<ListerRecusQuery>();

        encaissement.MapGet("/eleves/{eleveId:guid}/recus", (Guid eleveId, ISender sender, CancellationToken ct) => sender.Send(new RecusEleveQuery(eleveId), ct).Ok())
            .Pour<RecusEleveQuery>();

        // Encaissement hors ligne rejoué : Idempotency-Key obligatoire.
        encaissement.MapPost("/encaissements/especes", (CleIdempotence cle, EspecesRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new EncaisserEspecesCommand(cle.Valeur, body.SaisieLe, body.EcheancierId, body.Montant), ct)
                    .Cree(recu => $"/api/finance/v1/paiements/{recu.PaiementId}"))
            .Pour<EncaisserEspecesCommand>();

        encaissement.MapGet("/moyens-paiement", (ISender sender, CancellationToken ct) => sender.Send(new MoyensPaiementQuery(), ct).Ok())
            .Pour<MoyensPaiementQuery>();

        encaissement.MapPut("/moyens-paiement", (ReglerMoyensPaiementCommand body, ISender sender, CancellationToken ct) => sender.Send(body, ct).SansContenu())
            .Pour<ReglerMoyensPaiementCommand>();

        // 202 : la confirmation arrive par le webhook de l'opérateur ; suivi sur /paiements/{id}.
        encaissement.MapPost("/paiements/mobile-money", (InitierPaiementMobileMoneyCommand body, ISender sender, CancellationToken ct) =>
                sender.Send(body, ct).Accepte(id => $"/api/finance/v1/paiements/{id}"))
            .Pour<InitierPaiementMobileMoneyCommand>();

        encaissement.MapGet("/paiements/{id:guid}", (Guid id, ISender sender, CancellationToken ct) => sender.Send(new ObtenirPaiementQuery(id), ct).Ok())
            .Pour<ObtenirPaiementQuery>();

        encaissement.MapPost("/recus/{numero}/annulation", (string numero, MotifRequete body, ISender sender, CancellationToken ct) =>
                sender.Send(new AnnulerRecuCommand(numero, body.Motif), ct).SansContenu())
            .Pour<AnnulerRecuCommand>();

        encaissement.MapGet("/recus/verification/{jeton}", (string jeton, ISender sender, CancellationToken ct) => sender.Send(new VerifierRecuQuery(jeton), ct).Ok())
            .Pour<VerifierRecuQuery>();

        encaissement.MapPost("/rapprochements/mobile-money", (RapprocherMobileMoneyCommand body, ISender sender, CancellationToken ct) => sender.Send(body, ct).Ok())
            .Pour<RapprocherMobileMoneyCommand>();
    }
}
