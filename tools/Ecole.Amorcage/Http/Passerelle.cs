using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Ecole.Amorcage.Http;

/// <summary>Appels JSON à la gateway. Réessaie sur 429 (limite de débit) et sur les erreurs passagères.</summary>
public sealed class Passerelle(Uri baseAdresse) : IDisposable
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };

    private readonly HttpClient _http = new() { BaseAddress = baseAdresse, Timeout = TimeSpan.FromSeconds(60) };

    public Task<T> GetAsync<T>(string chemin, Session session, CancellationToken ct) => EnvoyerAsync<T>(HttpMethod.Get, chemin, null, session, null, ct);

    public Task<T> PostAsync<T>(string chemin, object? corps, Session? session, CancellationToken ct, Guid? cleIdempotence = null) =>
        EnvoyerAsync<T>(HttpMethod.Post, chemin, corps, session, cleIdempotence, ct);

    public Task PostAsync(string chemin, object? corps, Session session, CancellationToken ct, Guid? cleIdempotence = null) =>
        EnvoyerAsync<JsonElement?>(HttpMethod.Post, chemin, corps, session, cleIdempotence, ct);

    public Task PutAsync(string chemin, object corps, Session session, CancellationToken ct, Guid? cleIdempotence = null) =>
        EnvoyerAsync<JsonElement?>(HttpMethod.Put, chemin, corps, session, cleIdempotence, ct);

    public void Dispose() => _http.Dispose();

    private async Task<T> EnvoyerAsync<T>(HttpMethod methode, string chemin, object? corps, Session? session, Guid? cle, CancellationToken ct)
    {
        for (var essai = 1; ; essai++)
        {
            using var requete = new HttpRequestMessage(methode, chemin.TrimStart('/'));
            if (session is not null)
            {
                requete.Headers.Authorization = new AuthenticationHeaderValue("Bearer", await session.JetonAsync(this, ct));
            }

            if (cle is { } c)
            {
                requete.Headers.Add("Idempotency-Key", c.ToString());
            }

            if (corps is not null)
            {
                requete.Content = JsonContent.Create(corps, corps.GetType(), options: Json);
            }

            HttpResponseMessage reponse;
            try
            {
                reponse = await _http.SendAsync(requete, ct);
            }
            catch (HttpRequestException) when (essai < 8)
            {
                await Task.Delay(TimeSpan.FromSeconds(2 * essai), ct);
                continue;
            }

            using (reponse)
            {
                if (reponse.StatusCode == HttpStatusCode.Unauthorized && session is not null && essai < 3)
                {
                    session.Invalider();
                    continue;
                }

                if ((reponse.StatusCode == HttpStatusCode.TooManyRequests || (int)reponse.StatusCode >= 502) && essai < 30)
                {
                    var attente = reponse.Headers.RetryAfter?.Delta ?? TimeSpan.FromSeconds(Math.Min(2 * essai, 15));
                    await Task.Delay(attente, ct);
                    continue;
                }

                var texte = await reponse.Content.ReadAsStringAsync(ct);
                if (!reponse.IsSuccessStatusCode)
                {
                    throw new ErreurPasserelle(reponse.StatusCode, methode.Method, chemin, texte);
                }

                return string.IsNullOrWhiteSpace(texte) ? default! : JsonSerializer.Deserialize<T>(texte, Json)!;
            }
        }
    }
}
