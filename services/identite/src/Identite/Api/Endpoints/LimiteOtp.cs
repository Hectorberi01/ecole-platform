using BuildingBlocks.Adapters.Redis;
using Identite.Application.Sessions.Commands.DemanderOtp;

namespace Identite.Api.Endpoints;

/// <summary>
/// Débit des OTP partagé entre instances (Redis), en plus de la règle du domaine (3 demandes par numéro en 15 min) :
/// demandes par IP et par numéro (numéros sans compte compris), vérifications par IP (essais de codes).
/// IP : premier X-Forwarded-For posé par la gateway (le service n'est joignable que par elle).
/// </summary>
public sealed class LimiteOtp(ILimiteurDebit limiteur) : IEndpointFilter
{
    public static readonly TimeSpan Fenetre = TimeSpan.FromMinutes(15);
    public const int DemandesParIp = 10;
    public const int DemandesParNumero = 5;
    public const int VerificationsParIp = 20;

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(next);
        var ip = Ip(context.HttpContext);
        var demande = context.Arguments.OfType<DemanderOtpCommand>().FirstOrDefault();
        var autorise = demande is null
            ? await limiteur.AutoriserAsync($"otp:verification:ip:{ip}", VerificationsParIp, Fenetre)
            : await limiteur.AutoriserAsync($"otp:demande:ip:{ip}", DemandesParIp, Fenetre)
              && await limiteur.AutoriserAsync($"otp:demande:numero:{demande.Telephone.Trim()}", DemandesParNumero, Fenetre);
        if (!autorise)
        {
            context.HttpContext.Response.Headers.RetryAfter = ((int)Fenetre.TotalSeconds).ToString(System.Globalization.CultureInfo.InvariantCulture);
            return Results.Problem(
                statusCode: StatusCodes.Status429TooManyRequests,
                title: "Trop de demandes de code : réessayez plus tard.",
                extensions: new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = "otp.trop-de-demandes" });
        }

        return await next(context);
    }

    private static string Ip(HttpContext http) =>
        http.Request.Headers["X-Forwarded-For"].ToString().Split(',')[0].Trim() is { Length: > 0 } transmise
            ? transmise
            : http.Connection.RemoteIpAddress?.ToString() ?? "inconnue";
}
