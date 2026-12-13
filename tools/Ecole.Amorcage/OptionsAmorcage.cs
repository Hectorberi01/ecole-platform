namespace Ecole.Amorcage;

/// <summary>Arguments et secrets (fichier .env de la prod locale : ADMIN_EMAIL, ADMIN_MOT_DE_PASSE, COMPTES_MOT_DE_PASSE).</summary>
public sealed record OptionsAmorcage(Uri Gateway, string AdminEmail, string AdminMotDePasse, string MotDePasseComptes, string FichierEtat, string DossierDonnees)
{
    public static OptionsAmorcage Lire(string[] args)
    {
        string Arg(string nom, string defaut)
        {
            var i = Array.IndexOf(args, nom);
            return i >= 0 && i + 1 < args.Length ? args[i + 1] : defaut;
        }

        var env = LireEnv(Arg("--env", "deploy/.env.prod"));
        string Secret(string cle) =>
            (Environment.GetEnvironmentVariable(cle) ?? env.GetValueOrDefault(cle)) is { Length: > 0 } v
                ? v
                : throw new InvalidOperationException($"{cle} manquant (variable d'environnement ou fichier --env).");

        return new OptionsAmorcage(
            new Uri(Arg("--gateway", "http://localhost:8080")),
            Secret("ADMIN_EMAIL"),
            Secret("ADMIN_MOT_DE_PASSE"),
            Secret("COMPTES_MOT_DE_PASSE"),
            Arg("--etat", "deploy/.amorcage-etat.json"),
            Arg("--donnees", Path.Combine(AppContext.BaseDirectory, "Donnees")));
    }

    private static Dictionary<string, string> LireEnv(string chemin) =>
        !File.Exists(chemin)
            ? []
            : File.ReadAllLines(chemin)
                .Where(l => l.Contains('=', StringComparison.Ordinal) && !l.TrimStart().StartsWith('#'))
                .Select(l => l.Split('=', 2))
                .ToDictionary(p => p[0].Trim(), p => p[1].Trim(), StringComparer.Ordinal);
}
