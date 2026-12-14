using System.Text;
using System.Text.Json;
using Ecole.Amorcage.Jeu;

namespace Ecole.Amorcage.Etapes;

/// <summary>Écrit deploy/comptes-amorcage.md (non versionné) : comptes pour se connecter à la prod locale.</summary>
public sealed class EtapeIdentifiants : IEtape
{
    public string Nom => "Fichier des identifiants";

    public async Task ExecuterAsync(ContexteAmorcage c, CancellationToken ct)
    {
        var noms = c.Jeu.Plateforme.GetProperty("ecoles").EnumerateArray().ToDictionary(e => JeuLauriers.Texte(e, "id"), e => JeuLauriers.Texte(e, "nom"), StringComparer.Ordinal);
        var md = new StringBuilder()
            .AppendLine("# Comptes de la prod locale (amorçage « Les Lauriers »)")
            .AppendLine()
            .AppendLine("Fichier généré par tools/Ecole.Amorcage, NON versionné. Client de bureau en mode http, onglet E-mail.")
            .AppendLine()
            .AppendLine("| Rôle | Nom | E-mail | Mot de passe | École |")
            .AppendLine("|---|---|---|---|---|")
            .AppendLine($"| Administrateur plateforme | Administrateur plateforme | {c.Options.AdminEmail} | {c.Options.AdminMotDePasse} | Plateforme |");
        foreach (var compte in c.Comptes.DistinctBy(x => (x.Email, x.Role, x.Ecole)).OrderBy(x => Ordre(x.Role)).ThenBy(x => x.Nom, StringComparer.Ordinal))
        {
            md.AppendLine($"| {compte.Role} | {compte.Nom} | {compte.Email} | {c.Options.MotDePasseComptes} | {noms.GetValueOrDefault(compte.Ecole, compte.Ecole)} |");
        }

        md.AppendLine()
            .AppendLine("## Familles (onglet Téléphone)")
            .AppendLine()
            .AppendLine("Le code SMS n'est pas envoyé en local : il s'affiche dans les logs du service communication (http://localhost:18888, Structured logs, « [simulé] Sms »).")
            .AppendLine()
            .AppendLine("| Parent | Téléphone | Enfants |")
            .AppendLine("|---|---|---|");
        foreach (var famille in Familles(c.Jeu.Scolarite.GetProperty("eleves")).Take(10))
        {
            md.AppendLine($"| {famille.Nom} | {famille.Telephone} | {string.Join(", ", famille.Enfants)} |");
        }

        var fiches = c.Jeu.Scolarite.GetProperty("eleves").EnumerateArray().ToDictionary(e => JeuLauriers.Texte(e, "id"), StringComparer.Ordinal);
        md.AppendLine()
            .AppendLine("## Élèves (onglet Téléphone)")
            .AppendLine()
            .AppendLine("| Élève | Téléphone |")
            .AppendLine("|---|---|");
        foreach (var (idDemo, telephone) in EtapeComptesEleves.Eleves)
        {
            md.AppendLine($"| {JeuLauriers.Texte(fiches[idDemo], "prenoms")} {JeuLauriers.Texte(fiches[idDemo], "nom")} | {telephone} |");
        }

        var fichier = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(c.Options.FichierEtat))!, "comptes-amorcage.md");
        await File.WriteAllTextAsync(fichier, md.ToString(), ct);
        ContexteAmorcage.Journal($"Identifiants écrits dans {fichier}");
    }

    private static int Ordre(string role) => Array.IndexOf(["Fondateur", "Directeur", "Censeur", "Secretaire", "Caissier", "Comptable", "Surveillant", "Enseignant"], role);

    /// <summary>Parents de plusieurs enfants d'abord (dont la famille Tossou du jeu de démo).</summary>
    private static IEnumerable<(string Nom, string Telephone, List<string> Enfants)> Familles(JsonElement eleves) =>
        eleves.EnumerateArray()
            .SelectMany(e => e.GetProperty("tuteurs").EnumerateArray().Select(t => (Tuteur: t, Enfant: $"{JeuLauriers.Texte(e, "prenoms")} {JeuLauriers.Texte(e, "nom")}")))
            .GroupBy(x => JeuLauriers.Texte(x.Tuteur, "telephone"), StringComparer.Ordinal)
            .Select(g => (Nom: JeuLauriers.Texte(g.First().Tuteur, "nom"), Telephone: g.Key, Enfants: g.Select(x => x.Enfant).Distinct(StringComparer.Ordinal).ToList()))
            .OrderByDescending(f => f.Enfants.Count)
            .ThenBy(f => f.Nom, StringComparer.Ordinal);
}
