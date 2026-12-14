using System.Globalization;
using System.Text.Json;
using Ecole.Amorcage.Http;
using Ecole.Amorcage.Jeu;

namespace Ecole.Amorcage.Etapes;

/// <summary>
/// Notes du 1er trimestre de Calavi : plans d'évaluation (censeur), évaluations saisies et publiées par chaque
/// enseignant affecté, demandes de modification, puis bulletins générés, validés et publiés comme dans le jeu.
/// </summary>
public sealed class EtapeEvaluation : IEtape
{
    private const string Base = "/api/evaluation/v1";

    public string Nom => "Évaluation : plans, notes et bulletins";

    public async Task ExecuterAsync(ContexteAmorcage c, CancellationToken ct)
    {
        var censeur = c.Compte(EtapeComptes.Censeur, c.Calavi);
        var jeu = c.Jeu.Evaluation;
        var classes = c.Jeu.Scolarite.GetProperty("classes").EnumerateArray().ToList();

        await PlansAsync(c, censeur, jeu, classes, ct);
        var evaluations = await EvaluationsAsync(c, jeu, ct);
        await DemandesAsync(c, jeu, evaluations, ct);
        await BulletinsAsync(c, censeur, jeu, ct);
    }

    /// <summary>Un plan par niveau (et série) : défini par la première classe du groupe.</summary>
    private static async Task PlansAsync(ContexteAmorcage c, Session censeur, JsonElement jeu, List<JsonElement> classes, CancellationToken ct)
    {
        foreach (var plan in jeu.GetProperty("plans").EnumerateArray())
        {
            var niveau = JeuLauriers.Texte(plan, "niveau");
            var poids = plan.GetProperty("poids");
            var matieres = plan.GetProperty("matieres").EnumerateArray()
                .Select(m => new { code = Correspondances.Matiere(JeuLauriers.Texte(m, "matiere")), libelle = JeuLauriers.Texte(m, "matiere"), coefficient = m.GetProperty("coefficient").GetInt32() })
                .ToList();
            foreach (var groupe in classes.Where(k => JeuLauriers.Texte(k, "niveau") == niveau).GroupBy(k => JeuLauriers.TexteOuNull(k, "serie")))
            {
                var cle = $"plan:{niveau}:{groupe.Key}";
                if (c.Etat.Fait(cle))
                {
                    continue;
                }

                var classe = c.Etat.Requis($"classe:{JeuLauriers.Texte(groupe.First(), "id")}");
                await c.Api.PutAsync($"{Base}/classes/{classe}/plan-evaluation", new
                {
                    matieres,
                    poidsInterrogations = poids.GetProperty("interrogation").GetInt32(),
                    poidsDevoirs = poids.GetProperty("devoir").GetInt32(),
                    poidsCompositions = poids.GetProperty("composition").GetInt32(),
                }, censeur, ct);
                c.Etat.NoterFait(cle);
            }
        }

        c.Etat.Enregistrer();
        ContexteAmorcage.Journal("Plans d'évaluation définis.");
    }

    /// <summary>Chaque évaluation est créée, notée et publiée par son enseignant ; renvoie les identifiants réels.</summary>
    private static async Task<Dictionary<string, Guid>> EvaluationsAsync(ContexteAmorcage c, JsonElement jeu, CancellationToken ct)
    {
        var employes = c.Jeu.Rh.GetProperty("employes").EnumerateArray().ToDictionary(e => JeuLauriers.Texte(e, "id"), StringComparer.Ordinal);
        var periodes = Periodes(c);
        var ids = new Dictionary<string, Guid>(StringComparer.Ordinal);
        var n = 0;
        foreach (var evaluation in jeu.GetProperty("evaluations").EnumerateArray())
        {
            var idDemo = JeuLauriers.Texte(evaluation, "id");
            var cle = $"evaluation:{idDemo}";
            var enseignant = c.Compte(EtapeComptes.EmailEmploye(employes[JeuLauriers.Texte(evaluation, "enseignantId")]), c.Calavi);
            try
            {
                if (c.Etat.Id(cle) is not { } id)
                {
                    var date = JeuLauriers.Date(evaluation, "date");
                    id = await c.Api.PostAsync<Guid>($"{Base}/evaluations", new
                    {
                        classeId = c.Etat.Requis($"classe:{JeuLauriers.Texte(evaluation, "classeId")}"),
                        matiere = Correspondances.Matiere(JeuLauriers.Texte(evaluation, "matiere")),
                        periodeId = periodes.Last(p => p.Debut <= date).Id,
                        type = JeuLauriers.Texte(evaluation, "type") == "devoir" ? "Devoir" : "Interrogation",
                        date,
                        bareme = evaluation.GetProperty("bareme").GetInt32(),
                    }, enseignant, ct);
                    c.Etat.Noter(cle, id);
                }

                ids[idDemo] = id;
                if (!c.Etat.Fait($"{cle}:notes"))
                {
                    var notes = evaluation.GetProperty("notes").EnumerateObject()
                        .Where(note => note.Value.ValueKind == JsonValueKind.Number)
                        .Select(note => new { eleveId = c.Etat.Requis($"eleve:{note.Name}"), valeur = note.Value.GetDecimal() })
                        .ToList();
                    // Évaluation sans aucune note saisie dans le jeu : elle reste à saisir.
                    if (notes.Count == 0)
                    {
                        continue;
                    }

                    await c.Api.PutAsync($"{Base}/evaluations/{id}/notes", new { saisieLe = DateTimeOffset.UtcNow, notes }, enseignant, ct, ContexteAmorcage.Cle($"{cle}:notes"));
                    c.Etat.NoterFait($"{cle}:notes");
                }

                if (JeuLauriers.Texte(evaluation, "statut") == "publiee" && !c.Etat.Fait($"{cle}:publiee"))
                {
                    await c.Api.PostAsync($"{Base}/evaluations/{id}/publication", null, enseignant, ct);
                    c.Etat.NoterFait($"{cle}:publiee");
                }
            }
            catch (ErreurPasserelle e) when ((int)e.Statut is 400 or 403 or 409 or 422)
            {
                ContexteAmorcage.Journal($"Évaluation {idDemo} ignorée : {e.Corps}");
            }

            if (++n % 50 == 0)
            {
                c.Etat.Enregistrer();
                ContexteAmorcage.Journal($"{n} évaluations");
            }
        }

        c.Etat.Enregistrer();
        ContexteAmorcage.Journal($"{ids.Count} évaluations notées.");
        return ids;
    }

    private static async Task DemandesAsync(ContexteAmorcage c, JsonElement jeu, Dictionary<string, Guid> evaluations, CancellationToken ct)
    {
        var employes = c.Jeu.Rh.GetProperty("employes").EnumerateArray().ToList();
        foreach (var demande in jeu.GetProperty("demandes").EnumerateArray())
        {
            var cle = $"demande-note:{JeuLauriers.Texte(demande, "id")}";
            if (c.Etat.Fait(cle) || !evaluations.TryGetValue(JeuLauriers.Texte(demande, "evaluationId"), out var evaluation))
            {
                continue;
            }

            var demandeur = employes.First(e => JeuLauriers.Texte(e, "nom") == JeuLauriers.Texte(demande, "demandeur"));
            var eleve = c.Etat.Requis($"eleve:{JeuLauriers.Texte(demande, "eleveId")}");
            try
            {
                var id = await c.Api.PostAsync<Guid>(
                    $"{Base}/evaluations/{evaluation}/notes/{eleve}/demandes-modification",
                    new { nouvelleValeur = demande.GetProperty("nouvelle").GetDecimal(), motif = JeuLauriers.Texte(demande, "motif") },
                    c.Compte(EtapeComptes.EmailEmploye(demandeur), c.Calavi),
                    ct);
                c.Etat.Noter(cle, id);
            }
            catch (ErreurPasserelle e) when ((int)e.Statut is 400 or 403 or 409 or 422)
            {
                ContexteAmorcage.Journal($"Demande {cle} ignorée : {e.Corps}");
            }
        }
    }

    /// <summary>Classes des enfants Tossou (3e A, 4e A) : bulletins publiés pour que la famille de démonstration les voie.</summary>
    private static readonly HashSet<string> ClassesFamilleDemo = ["c13", "c15"];

    /// <summary>Bulletins du 1er trimestre : générés, validés puis publiés selon l'état du jeu.</summary>
    private static async Task BulletinsAsync(ContexteAmorcage c, Session censeur, JsonElement jeu, CancellationToken ct)
    {
        var periode = c.Etat.Requis("periode:1");
        var directeur = c.Compte(EtapeComptes.Directeur, c.Calavi);
        foreach (var bulletin in jeu.GetProperty("bulletins").EnumerateObject())
        {
            var etat = ClassesFamilleDemo.Contains(bulletin.Name) ? "publie" : bulletin.Value.GetString();
            if (etat == "non-genere")
            {
                continue;
            }

            var chemin = $"{Base}/classes/{c.Etat.Requis($"classe:{bulletin.Name}")}/periodes/{periode}/bulletins";
            var cle = $"bulletins:{bulletin.Name}";
            try
            {
                if (!c.Etat.Fait($"{cle}:generes"))
                {
                    await c.Api.PostAsync<JsonElement>(chemin, null, censeur, ct);
                    c.Etat.NoterFait($"{cle}:generes");
                }

                if (etat is "valide" or "publie" && !c.Etat.Fait($"{cle}:valides"))
                {
                    await c.Api.PostAsync<JsonElement>($"{chemin}/validation", null, censeur, ct);
                    c.Etat.NoterFait($"{cle}:valides");
                }

                if (etat == "publie" && !c.Etat.Fait($"{cle}:publies"))
                {
                    await c.Api.PostAsync<JsonElement>($"{chemin}/publication", null, directeur, ct);
                    c.Etat.NoterFait($"{cle}:publies");
                }
            }
            catch (ErreurPasserelle e) when ((int)e.Statut is 400 or 403 or 409 or 422)
            {
                ContexteAmorcage.Journal($"Bulletins de {bulletin.Name} : {e.Corps}");
            }
        }

        c.Etat.Enregistrer();
        ContexteAmorcage.Journal("Bulletins du 1er trimestre traités.");
    }

    /// <summary>Périodes de l'année ouverte, dans l'ordre, avec leur date de début.</summary>
    private static List<(Guid Id, DateOnly Debut)> Periodes(ContexteAmorcage c)
    {
        var annee = c.Jeu.Scolarite.GetProperty("annees").EnumerateArray().Single(a => JeuLauriers.Texte(a, "statut") == "ouverte");
        return annee.GetProperty("periodes").EnumerateArray()
            .Select((p, i) => (c.Etat.Requis($"periode:{i + 1}"), DateOnly.Parse(JeuLauriers.Texte(p, "debut"), CultureInfo.InvariantCulture)))
            .ToList();
    }
}
