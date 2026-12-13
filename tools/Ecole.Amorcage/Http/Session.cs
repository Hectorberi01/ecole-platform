using System.Text.Json;

namespace Ecole.Amorcage.Http;

/// <summary>Compte connecté par e-mail et mot de passe, éventuellement placé dans une école (jeton renouvelé au besoin).</summary>
public sealed class Session(string email, string motDePasse, Guid? ecole = null)
{
    private string? _jeton;
    private DateTimeOffset _expireLe;

    public string Email { get; } = email;

    public Guid? Ecole { get; } = ecole;

    public Session DansEcole(Guid autre) => new(Email, motDePasse, autre);

    public void Invalider() => _jeton = null;

    public async Task<string> JetonAsync(Passerelle passerelle, CancellationToken ct)
    {
        if (_jeton is not null && _expireLe > DateTimeOffset.UtcNow.AddMinutes(1))
        {
            return _jeton;
        }

        var session = await passerelle.PostAsync<JsonElement>(
            "/api/identite/v1/auth/connexion", new { email = Email, motDePasse, appareilId = "amorcage" }, null, ct);
        if (Ecole is { } e && Lire(session, "ecoleId") != e.ToString())
        {
            session = await passerelle.PostAsync<JsonElement>(
                "/api/identite/v1/auth/jetons/rafraichissement",
                new { sessionId = session.GetProperty("sessionId").GetGuid(), jetonRafraichissement = session.GetProperty("jetonRafraichissement").GetString(), ecoleId = e },
                null,
                ct);
        }

        _jeton = session.GetProperty("jetonAcces").GetString();
        _expireLe = session.GetProperty("accesExpireLe").GetDateTimeOffset();
        return _jeton!;
    }

    private static string? Lire(JsonElement element, string propriete) =>
        element.TryGetProperty(propriete, out var valeur) && valeur.ValueKind == JsonValueKind.String ? valeur.GetString() : null;
}
