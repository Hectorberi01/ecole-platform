using System.Net;
using Microsoft.Net.Http.Headers;
using Scolarite.Application.Abstractions;

namespace Scolarite.Infrastructure.Adapters.Identite;

/// <summary>
/// Confirmation du code par Identité (POST /auth/otp/confirmation) avec le jeton de l'utilisateur relayé :
/// Identité vérifie le code du titulaire du jeton, qui est l'utilisateur courant.
/// </summary>
internal sealed class ConfirmationOtpIdentite(HttpClient http, IHttpContextAccessor contexte) : IConfirmationOtp
{
    public const string Chemin = "api/identite/v1/auth/otp/confirmation";

    public async Task<bool> ConfirmerAsync(Guid utilisateurId, string code, CancellationToken cancellationToken)
    {
        if (contexte.HttpContext?.Request.Headers[HeaderNames.Authorization].ToString() is not { Length: > 0 } jeton)
        {
            return false;
        }

        using var requete = new HttpRequestMessage(HttpMethod.Post, Chemin) { Content = JsonContent.Create(new { Code = code }) };
        requete.Headers.TryAddWithoutValidation(HeaderNames.Authorization, jeton);
        using var reponse = await http.SendAsync(requete, cancellationToken);

        // 4xx : code faux, expiré ou bloqué. Une panne d'Identité remonte en exception (pas de consentement par défaut).
        if (reponse.IsSuccessStatusCode)
        {
            return true;
        }

        if ((int)reponse.StatusCode is >= 400 and < 500 && reponse.StatusCode != HttpStatusCode.TooManyRequests)
        {
            return false;
        }

        reponse.EnsureSuccessStatusCode();
        return false;
    }
}
