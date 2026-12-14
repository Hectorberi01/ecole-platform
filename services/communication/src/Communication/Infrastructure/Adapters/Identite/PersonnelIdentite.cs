using Communication.Application.Abstractions;
using Microsoft.Net.Http.Headers;

namespace Communication.Infrastructure.Adapters.Identite;

/// <summary>Personnel de l'école lu chez Identité (GET /utilisateurs/interlocuteurs) avec le jeton de l'utilisateur relayé. Panne : exception (pas d'envoi par défaut).</summary>
internal sealed class PersonnelIdentite(HttpClient http, IHttpContextAccessor contexte) : IPersonnelEcole
{
    public const string Chemin = "api/identite/v1/utilisateurs/interlocuteurs";

    public async Task<IReadOnlyCollection<Guid>> MembresAsync(CancellationToken cancellationToken)
    {
        if (contexte.HttpContext?.Request.Headers[HeaderNames.Authorization].ToString() is not { Length: > 0 } jeton)
        {
            return [];
        }

        using var requete = new HttpRequestMessage(HttpMethod.Get, Chemin);
        requete.Headers.TryAddWithoutValidation(HeaderNames.Authorization, jeton);
        using var reponse = await http.SendAsync(requete, cancellationToken);
        reponse.EnsureSuccessStatusCode();
        var membres = await reponse.Content.ReadFromJsonAsync<List<Membre>>(cancellationToken) ?? [];
        return membres.Select(m => m.Id).ToHashSet();
    }

    private sealed record Membre(Guid Id);
}
