using Communication.Application.Abstractions;

namespace Communication.Infrastructure.Adapters.Sms;

internal static class Http
{
    /// <summary>Réponse du fournisseur ramenée à un résultat : une erreur réseau ou HTTP n'est jamais levée.</summary>
    public static async Task<EnvoiFournisseur> EnvoyerAsync(HttpClient http, HttpRequestMessage requete, CancellationToken cancellationToken)
    {
        try
        {
            using var reponse = await http.SendAsync(requete, cancellationToken);
            return reponse.IsSuccessStatusCode
                ? EnvoiFournisseur.Ok
                : new EnvoiFournisseur(false, $"HTTP {(int)reponse.StatusCode} : {Tronquer(await reponse.Content.ReadAsStringAsync(cancellationToken))}");
        }
        catch (HttpRequestException ex)
        {
            return new EnvoiFournisseur(false, ex.Message);
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return new EnvoiFournisseur(false, "Délai dépassé.");
        }
    }

    private static string Tronquer(string texte) => texte.Length > 300 ? texte[..300] : texte;
}
