using System.Text.Json;

namespace Ecole.Amorcage.Etat;

/// <summary>Identifiants créés, par clé du jeu de démo (ex. "eleve:e12") : une relance reprend là où l'amorçage s'est arrêté.</summary>
public sealed class EtatAmorcage
{
    private readonly string _fichier;
    private readonly Dictionary<string, string> _valeurs;

    private EtatAmorcage(string fichier, Dictionary<string, string> valeurs)
    {
        _fichier = fichier;
        _valeurs = valeurs;
    }

    public static EtatAmorcage Charger(string fichier) =>
        new(fichier, File.Exists(fichier) ? JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(fichier))! : new Dictionary<string, string>(StringComparer.Ordinal));

    public Guid? Id(string cle) => _valeurs.TryGetValue(cle, out var v) ? Guid.Parse(v) : null;

    public bool Fait(string cle) => _valeurs.ContainsKey(cle);

    public Guid Requis(string cle) => Id(cle) ?? throw new InvalidOperationException($"{cle} n'a pas encore été créé.");

    public void Noter(string cle, Guid id) => _valeurs[cle] = id.ToString();

    public void NoterFait(string cle) => _valeurs[cle] = Guid.Empty.ToString();

    public void Enregistrer() => File.WriteAllText(_fichier, JsonSerializer.Serialize(_valeurs, new JsonSerializerOptions { WriteIndented = true }));
}
