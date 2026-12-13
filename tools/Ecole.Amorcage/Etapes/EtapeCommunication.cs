using Ecole.Amorcage.Jeu;

namespace Ecole.Amorcage.Etapes;

/// <summary>Annonces de Calavi : publiées par la direction (école, personnel) ou le censeur (une classe).</summary>
public sealed class EtapeCommunication : IEtape
{
    public string Nom => "Communication : annonces";

    public async Task ExecuterAsync(ContexteAmorcage c, CancellationToken ct)
    {
        var directeur = c.Compte(EtapeComptes.Directeur, c.Calavi);
        var censeur = c.Compte(EtapeComptes.Censeur, c.Calavi);
        var classes = c.Jeu.Scolarite.GetProperty("classes").EnumerateArray().ToDictionary(k => JeuLauriers.Texte(k, "nom"), k => JeuLauriers.Texte(k, "id"), StringComparer.Ordinal);
        foreach (var annonce in c.Jeu.Communication.GetProperty("annonces").EnumerateArray())
        {
            var cle = $"annonce:{JeuLauriers.Texte(annonce, "id")}";
            if (c.Etat.Fait(cle))
            {
                continue;
            }

            var (cible, auteur, classe) = JeuLauriers.Texte(annonce, "public") switch
            {
                "Une classe" => ("Classes", censeur, (Guid?)c.Etat.Requis($"classe:{classes[JeuLauriers.Texte(annonce, "classe")]}")),
                "Le personnel" => ("Personnel", directeur, null),
                _ => ("Ecole", directeur, null),
            };
            var id = await c.Api.PostAsync<Guid>("/api/communication/v1/annonces", new
            {
                titre = JeuLauriers.Texte(annonce, "titre"),
                corps = JeuLauriers.Texte(annonce, "texte"),
                cible,
                classes = classe is { } k ? new[] { k } : null,
            }, auteur, ct);
            c.Etat.Noter(cle, id);
        }

        c.Etat.Enregistrer();
        ContexteAmorcage.Journal("Annonces publiées.");
    }
}
