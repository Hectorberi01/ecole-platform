using System.Net.Http.Json;
using System.Text.Json;

namespace BuildingBlocks.Testing;

public static class ReponsesHttp
{
    /// <summary>Champ code du ProblemDetails de la réponse.</summary>
    public static async Task<string?> CodeAsync(this HttpResponseMessage reponse)
    {
        ArgumentNullException.ThrowIfNull(reponse);
        var probleme = await reponse.Content.ReadFromJsonAsync<JsonElement>();
        return probleme.TryGetProperty("code", out var code) ? code.GetString() : null;
    }

    public static string? EnTete(this HttpResponseMessage reponse, string nom)
    {
        ArgumentNullException.ThrowIfNull(reponse);
        return reponse.Headers.TryGetValues(nom, out var valeurs) ? valeurs.FirstOrDefault() : null;
    }
}
