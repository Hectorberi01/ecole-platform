using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Web.Api;
using Identite.Application.Sessions.Commands.ChoisirNouveauMotDePasse;
using Identite.Application.Sessions.Commands.ConfirmerOtp;
using Identite.Application.Sessions.Commands.DemanderCodeConfirmation;
using Identite.Application.Sessions.Commands.DemanderOtp;
using Identite.Application.Sessions.Commands.DemanderReinitialisation;
using Identite.Application.Sessions.Commands.RafraichirSession;
using Identite.Application.Sessions.Commands.SeConnecterParMotDePasse;
using Identite.Application.Sessions.Commands.VerifierOtp;

namespace Identite.Api.Endpoints;

internal static class AuthEndpoints
{
    public static void MapAuthEndpoints(this RouteGroupBuilder api)
    {
        var auth = api.SousDomaine("Authentification").MapGroup("/auth");

        auth.MapPost("/otp", (DemanderOtpCommand body, ISender sender, CancellationToken ct) => sender.Send(body, ct).Ok())
            .Pour<DemanderOtpCommand>()
            .AddEndpointFilter<LimiteOtp>();

        auth.MapPost("/otp/verification", (VerifierOtpCommand body, ISender sender, CancellationToken ct) => sender.Send(body, ct).Ok())
            .Pour<VerifierOtpCommand>()
            .AddEndpointFilter<LimiteOtp>();

        auth.MapPost("/otp/moi", (ISender sender, CancellationToken ct) => sender.Send(new DemanderCodeConfirmationCommand(), ct).Ok())
            .Pour<DemanderCodeConfirmationCommand>();

        // Confirmation par code d'une opération d'un autre service (le service relaie le jeton de l'utilisateur).
        auth.MapPost("/otp/confirmation", (ConfirmerOtpCommand body, ISender sender, CancellationToken ct) => sender.Send(body, ct).SansContenu())
            .Pour<ConfirmerOtpCommand>();

        // Mot de passe oublié : code par e-mail, puis nouveau mot de passe (limités par adresse IP comme les codes SMS).
        auth.MapPost("/mot-de-passe/oubli", (DemanderReinitialisationCommand body, ISender sender, CancellationToken ct) => sender.Send(body, ct).Ok())
            .Pour<DemanderReinitialisationCommand>()
            .AddEndpointFilter<LimiteOtp>();

        auth.MapPost("/mot-de-passe/nouveau", (ChoisirNouveauMotDePasseCommand body, ISender sender, CancellationToken ct) => sender.Send(body, ct).SansContenu())
            .Pour<ChoisirNouveauMotDePasseCommand>()
            .AddEndpointFilter<LimiteOtp>();

        auth.MapPost("/connexion", (SeConnecterParMotDePasseCommand body, ISender sender, CancellationToken ct) => sender.Send(body, ct).Ok())
            .Pour<SeConnecterParMotDePasseCommand>();

        // Public (écart au cahier) : le jeton d'accès a souvent expiré quand l'app rafraîchit ; le jeton de rafraîchissement fait foi.
        auth.MapPost("/jetons/rafraichissement", (RafraichirSessionCommand body, ISender sender, CancellationToken ct) => sender.Send(body, ct).Ok())
            .Pour<RafraichirSessionCommand>();
    }
}
