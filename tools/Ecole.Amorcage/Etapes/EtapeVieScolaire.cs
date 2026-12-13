using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using Ecole.Amorcage.Http;
using Ecole.Amorcage.Jeu;

namespace Ecole.Amorcage.Etapes;

/// <summary>
/// Vie scolaire de Calavi : emplois du temps publiés (censeur), séances planifiées depuis la rentrée, appels
/// passés par le surveillant avec les absences du jeu (demi-journées), incidents et sanctions.
/// Les justificatifs (déposés par les parents) ne sont pas rejoués : les absences restent non justifiées.
/// </summary>
public sealed partial class EtapeVieScolaire : IEtape
{
    private const string Base = "/api/vie-scolaire/v1";
    private const string Surveillant = "pacome.adjaho@leslauriers.bj";
    private static readonly string[] Jours = ["Lundi", "Mardi", "Mercredi", "Jeudi", "Vendredi", "Samedi"];

    public string Nom => "Vie scolaire : emplois du temps, appels, discipline";

    public async Task ExecuterAsync(ContexteAmorcage c, CancellationToken ct)
    {
        var censeur = c.Compte(EtapeComptes.Censeur, c.Calavi);
        await EmploisDuTempsAsync(c, censeur, ct);
        await AppelsAsync(c, censeur, ct);
        await DisciplineAsync(c, censeur, ct);
    }

    private static async Task EmploisDuTempsAsync(ContexteAmorcage c, Session censeur, CancellationToken ct)
    {
        var annee = c.Etat.Requis("annee:2026-2027");
        var employes = c.Jeu.Rh.GetProperty("employes").EnumerateArray().ToDictionary(e => JeuLauriers.Texte(e, "id"), StringComparer.Ordinal);
        foreach (var classe in c.Jeu.VieScolaire.GetProperty("cours").EnumerateArray().GroupBy(k => JeuLauriers.Texte(k, "classeId")))
        {
            var cle = $"edt:{classe.Key}";
            if (c.Etat.Fait(cle))
            {
                continue;
            }

            var classeId = c.Etat.Requis($"classe:{classe.Key}");
            // Cours du jeu sans enseignant affecté : pas de créneau.
            var creneaux = classe.Where(k => k.GetProperty("enseignantId").ValueKind == JsonValueKind.String).Select(k =>
            {
                var debut = TimeOnly.Parse(JeuLauriers.Texte(k, "debut"), CultureInfo.InvariantCulture);
                return new
                {
                    jour = Jours[k.GetProperty("jour").GetInt32()],
                    debut,
                    fin = debut.AddHours(k.GetProperty("duree").GetInt32()),
                    matiere = Correspondances.Matiere(JeuLauriers.Texte(k, "matiere")),
                    enseignant = c.Etat.Requis($"utilisateur:{EtapeComptes.EmailEmploye(employes[JeuLauriers.Texte(k, "enseignantId")])}"),
                    salle = JeuLauriers.TexteOuNull(k, "salle"),
                };
            }).ToList();
            try
            {
                await c.Api.PutAsync($"{Base}/classes/{classeId}/emploi-du-temps", new { anneeScolaireId = annee, creneaux }, censeur, ct);
                await c.Api.PostAsync($"{Base}/classes/{classeId}/emploi-du-temps/publication", new { anneeScolaireId = annee }, censeur, ct);
                c.Etat.NoterFait(cle);
            }
            catch (ErreurPasserelle e) when ((int)e.Statut is 400 or 409 or 422)
            {
                ContexteAmorcage.Journal($"Emploi du temps de {classe.Key} non publié : {e.Corps}");
            }
        }

        c.Etat.Enregistrer();
        ContexteAmorcage.Journal("Emplois du temps publiés.");
    }

    /// <summary>Séances de chaque semaine passée, puis appel de chacune : absents d'après les demi-journées du jeu.</summary>
    private static async Task AppelsAsync(ContexteAmorcage c, Session censeur, CancellationToken ct)
    {
        var surveillant = c.Compte(Surveillant, c.Calavi);
        var rentree = c.Jeu.Scolarite.GetProperty("annees").EnumerateArray().Single(a => JeuLauriers.Texte(a, "statut") == "ouverte");
        var lundi = LundiDe(JeuLauriers.Date(rentree, "debut"));
        var aujourdhui = DateOnly.FromDateTime(DateTime.Today);

        var absences = new HashSet<(Guid Eleve, DateOnly Date, string DemiJournee)>();
        foreach (var a in c.Jeu.VieScolaire.GetProperty("absences").EnumerateArray())
        {
            if (c.Etat.Id($"eleve:{JeuLauriers.Texte(a, "eleveId")}") is not { } eleve)
            {
                continue;
            }

            var date = JeuLauriers.Date(a, "date");
            var seance = JeuLauriers.Texte(a, "seance");
            foreach (var demi in seance == "Journée" ? ["matin", "apres-midi"] : new[] { seance == "Après-midi" ? "apres-midi" : "matin" })
            {
                absences.Add((eleve, date, demi));
            }
        }

        var eleves = new Dictionary<Guid, List<Guid>>();
        var appels = 0;
        for (; lundi < aujourdhui; lundi = lundi.AddDays(7))
        {
            if (!c.Etat.Fait($"seances:{lundi:yyyy-MM-dd}"))
            {
                await c.Api.PostAsync<JsonElement>($"{Base}/seances/planification", new { lundi }, censeur, ct);
                c.Etat.NoterFait($"seances:{lundi:yyyy-MM-dd}");
            }

            var fin = lundi.AddDays(6) < aujourdhui ? lundi.AddDays(6) : aujourdhui.AddDays(-1);
            var seances = await c.Api.GetAsync<JsonElement>($"{Base}/seances?du={lundi:yyyy-MM-dd}&au={fin:yyyy-MM-dd}", surveillant, ct);
            foreach (var seance in seances.EnumerateArray().Where(s => !s.GetProperty("appelValide").GetBoolean()))
            {
                var classe = seance.GetProperty("classeId").GetGuid();
                if (!eleves.TryGetValue(classe, out var liste))
                {
                    liste = await ElevesDeLaClasseAsync(c, surveillant, classe, ct);
                    eleves[classe] = liste;
                }

                var date = DateOnly.Parse(JeuLauriers.Texte(seance, "date"), CultureInfo.InvariantCulture);
                var demi = TimeOnly.Parse(JeuLauriers.Texte(seance, "debut"), CultureInfo.InvariantCulture).Hour < 13 ? "matin" : "apres-midi";
                var presences = liste.Select(e => new { eleveId = e, etat = absences.Contains((e, date, demi)) ? "Absent" : "Present" }).ToList();
                var id = seance.GetProperty("id").GetGuid();
                try
                {
                    await c.Api.PostAsync($"{Base}/seances/{id}/appel", new { saisieLe = DateTimeOffset.UtcNow, presences }, surveillant, ct, ContexteAmorcage.Cle($"appel:{id}"));
                }
                catch (ErreurPasserelle e) when ((int)e.Statut is 400 or 409 or 422)
                {
                    ContexteAmorcage.Journal($"Appel {id} ignoré : {e.Corps}");
                }

                if (++appels % 250 == 0)
                {
                    ContexteAmorcage.Journal($"{appels} appels");
                }
            }

            c.Etat.Enregistrer();
        }

        ContexteAmorcage.Journal($"{appels} appels validés depuis la rentrée.");
    }

    private static async Task<List<Guid>> ElevesDeLaClasseAsync(ContexteAmorcage c, Session session, Guid classe, CancellationToken ct)
    {
        var page = await c.Api.GetAsync<JsonElement>($"/api/scolarite/v1/eleves?classeId={classe}&taille=200", session, ct);
        return page.EnumerateArray().Select(e => e.GetProperty("id").GetGuid()).ToList();
    }

    private static async Task DisciplineAsync(ContexteAmorcage c, Session censeur, CancellationToken ct)
    {
        var surveillant = c.Compte(Surveillant, c.Calavi);
        var directeur = c.Compte(EtapeComptes.Directeur, c.Calavi);
        var jeu = c.Jeu.VieScolaire;
        foreach (var incident in jeu.GetProperty("incidents").EnumerateArray())
        {
            var cle = $"incident:{JeuLauriers.Texte(incident, "id")}";
            if (c.Etat.Fait(cle))
            {
                continue;
            }

            var id = await c.Api.PostAsync<Guid>($"{Base}/incidents", new
            {
                date = JeuLauriers.Date(incident, "date"),
                description = $"{JeuLauriers.Texte(incident, "description")} ({JeuLauriers.Texte(incident, "lieu")})",
                gravite = JeuLauriers.Texte(incident, "gravite") switch { "mineur" => 1, "moyen" => 2, "grave" => 3, _ => 4 },
                eleves = incident.GetProperty("eleves").EnumerateArray().Select(e => c.Etat.Requis($"eleve:{e.GetString()}")).ToList(),
            }, surveillant, ct);
            c.Etat.Noter(cle, id);
        }

        foreach (var sanction in jeu.GetProperty("sanctions").EnumerateArray())
        {
            var cle = $"sanction:{JeuLauriers.Texte(sanction, "id")}";
            if (c.Etat.Fait(cle))
            {
                continue;
            }

            var type = JeuLauriers.Texte(sanction, "type") switch
            {
                "Exclusion temporaire" => "ExclusionTemporaire",
                "Exclusion définitive" => "ExclusionDefinitive",
                "Travail d’intérêt général" => "TravailDInteretGeneral",
                var t => t,
            };
            var duree = JeuLauriers.TexteOuNull(sanction, "duree") is { } texte && Nombre().Match(texte) is { Success: true } m ? int.Parse(m.Value, CultureInfo.InvariantCulture) : (int?)null;
            var incident = JeuLauriers.TexteOuNull(sanction, "incidentId") is { } i ? c.Etat.Id($"incident:{i}") : null;
            try
            {
                var id = await c.Api.PostAsync<Guid>($"{Base}/sanctions", new
                {
                    eleveId = c.Etat.Requis($"eleve:{JeuLauriers.Texte(sanction, "eleveId")}"),
                    type,
                    debut = JeuLauriers.Date(sanction, "date"),
                    duree,
                    incidentId = incident,
                }, censeur, ct);
                c.Etat.Noter(cle, id);
                if (JeuLauriers.Texte(sanction, "statut") is "validee" or "executee")
                {
                    await c.Api.PostAsync($"{Base}/sanctions/{id}/validation", new { validee = true }, directeur, ct);
                }
            }
            catch (ErreurPasserelle e) when ((int)e.Statut is 400 or 409 or 422)
            {
                ContexteAmorcage.Journal($"Sanction {cle} ignorée : {e.Corps}");
            }
        }

        c.Etat.Enregistrer();
        ContexteAmorcage.Journal("Incidents et sanctions enregistrés.");
    }

    private static DateOnly LundiDe(DateOnly date) => date.AddDays(-(((int)date.DayOfWeek + 6) % 7));

    [GeneratedRegex(@"\d+")]
    private static partial Regex Nombre();
}
