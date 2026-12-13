using System.Text.Json;

namespace Ecole.Amorcage.Jeu;

/// <summary>Jeu de démonstration du client de bureau (Donnees/*.json, exporté de clients/ecole-desktop/src/demo).</summary>
public sealed class JeuLauriers(string dossier)
{
    public const string Calavi = "e-calavi";

    public static readonly string[] EcolesDuGroupe = [Calavi, "e-cotonou", "e-porto"];

    private readonly Dictionary<string, JsonElement> _fichiers = new(StringComparer.Ordinal);

    public JsonElement Plateforme => Fichier("plateforme");

    public JsonElement Comptes => Fichier("comptes").GetProperty("comptes");

    public JsonElement Rh => Fichier("rh");

    public JsonElement Scolarite => Fichier("scolarite");

    public JsonElement Finance => Fichier("finance");

    public JsonElement Evaluation => Fichier("evaluation");

    public JsonElement VieScolaire => Fichier("vieScolaire");

    public JsonElement Communication => Fichier("communication");

    public static string Texte(JsonElement e, string propriete) => e.GetProperty(propriete).GetString()!;

    public static string? TexteOuNull(JsonElement e, string propriete) =>
        e.TryGetProperty(propriete, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    public static DateOnly Date(JsonElement e, string propriete) => DateOnly.Parse(Texte(e, propriete), System.Globalization.CultureInfo.InvariantCulture);

    private JsonElement Fichier(string nom)
    {
        if (!_fichiers.TryGetValue(nom, out var element))
        {
            element = JsonDocument.Parse(File.ReadAllText(Path.Combine(dossier, $"{nom}.json"))).RootElement;
            _fichiers[nom] = element;
        }

        return element;
    }
}
