using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Ecole.Amorcage.Jeu;

namespace Ecole.Amorcage.Etapes;

/// <summary>Catalogue d'offres et écoles clientes ; les écoles actives sont provisionnées dans tous les services.</summary>
public sealed class EtapePlateforme : IEtape
{
    private const string Base = "/api/plateforme/v1";

    /// <summary>Même identifiant de groupe à chaque relance.</summary>
    public static readonly Guid GroupeLauriers = new(SHA256.HashData(Encoding.UTF8.GetBytes("groupe-scolaire:les-lauriers")).AsSpan(0, 16));

    public string Nom => "Plateforme : offres et écoles clientes";

    public async Task ExecuterAsync(ContexteAmorcage c, CancellationToken ct)
    {
        foreach (var offre in c.Jeu.Plateforme.GetProperty("offres").EnumerateArray().Where(o => JeuLauriers.Texte(o, "statut") == "active"))
        {
            var cle = $"offre:{JeuLauriers.Texte(offre, "id")}";
            if (!c.Etat.Fait(cle))
            {
                var prix = offre.GetProperty("prixParEleve").GetInt64();
                var quota = offre.GetProperty("smsParEleve").GetInt32() * 500;
                c.Etat.Noter(cle, await c.Api.PostAsync<Guid>($"{Base}/offres", new { nom = JeuLauriers.Texte(offre, "nom"), prixParEleve = prix, quotaSmsMensuel = quota }, c.Admin, ct));
            }
        }

        foreach (var ecole in c.Jeu.Plateforme.GetProperty("ecoles").EnumerateArray())
        {
            await EcoleAsync(c, ecole, ct);
        }

        c.Etat.Enregistrer();
    }

    private static async Task EcoleAsync(ContexteAmorcage c, JsonElement ecole, CancellationToken ct)
    {
        var idDemo = JeuLauriers.Texte(ecole, "id");
        var statut = JeuLauriers.Texte(ecole, "statut");
        if (statut == "resiliee")
        {
            return;
        }

        var cle = $"ecole:{idDemo}";
        var nom = JeuLauriers.Texte(ecole, "nom");
        var duGroupe = JeuLauriers.EcolesDuGroupe.Contains(idDemo);
        if (c.Etat.Id(cle) is null)
        {
            var id = await c.Api.PostAsync<Guid>($"{Base}/ecoles-clientes", new
            {
                nom,
                ville = JeuLauriers.Texte(ecole, "ville"),
                pays = "BJ",
                nomContact = duGroupe ? "Barthélemy Akakpo" : JeuLauriers.Texte(ecole, "contact"),
                fonctionContact = duGroupe ? "Fondateur" : "Direction",
                telephoneContact = JeuLauriers.Texte(ecole, "telephone"),
                groupeScolaireId = duGroupe ? EtapePlateforme.GroupeLauriers : (Guid?)null,
            }, c.Admin, ct);
            c.Etat.Noter(cle, id);
            ContexteAmorcage.Journal($"École cliente {nom} ({statut})");
        }

        var ecoleId = c.Etat.Requis(cle);
        var cleStatut = $"{cle}:statut";
        if (c.Etat.Fait(cleStatut))
        {
            return;
        }

        switch (statut)
        {
            case "active" or "suspendue":
                var offre = c.Etat.Id($"offre:{JeuLauriers.Texte(ecole, "offreId")}") ?? c.Etat.Requis("offre:o-etablissement");
                await c.Api.PostAsync<Guid>($"{Base}/ecoles-clientes/{ecoleId}/abonnement/activation", new { offreId = offre, debut = new DateOnly(2026, 9, 1) }, c.Admin, ct);
                if (statut == "suspendue")
                {
                    await c.Api.PostAsync($"{Base}/ecoles-clientes/{ecoleId}/abonnement/suspension", new { motif = "Factures SaaS impayées depuis octobre." }, c.Admin, ct);
                }

                break;
            case "essai":
                var fin = JeuLauriers.Date(ecole, "finAbonnement");
                var jours = Math.Clamp(fin.DayNumber - DateOnly.FromDateTime(DateTime.Today).DayNumber, 1, 60);
                await c.Api.PostAsync($"{Base}/ecoles-clientes/{ecoleId}/essai", new { jours }, c.Admin, ct);
                break;
        }

        c.Etat.NoterFait(cleStatut);
    }
}
