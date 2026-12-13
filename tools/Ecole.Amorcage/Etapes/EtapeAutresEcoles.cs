using System.Text.Json;
using Ecole.Amorcage.Http;
using Ecole.Amorcage.Jeu;

namespace Ecole.Amorcage.Etapes;

/// <summary>
/// Cotonou et Porto-Novo, plus légères que Calavi : comptes de direction, année et classes, grilles, élèves
/// fictifs (noms recomposés à partir du jeu de Calavi), inscriptions, frais encaissés et enseignants sous contrat.
/// </summary>
public sealed class EtapeAutresEcoles : IEtape
{
    private static readonly (string Ecole, string Suffixe, int Eleves, int Enseignants, int Indicatif)[] Ecoles =
    [
        ("e-cotonou", "cotonou", 500, 22, 93),
        ("e-porto", "porto-novo", 260, 13, 94),
    ];

    public string Nom => "Cotonou et Porto-Novo : élèves, frais et personnel";

    public async Task ExecuterAsync(ContexteAmorcage c, CancellationToken ct)
    {
        foreach (var (ecoleDemo, suffixe, nombreEleves, nombreEnseignants, indicatif) in Ecoles)
        {
            var ecole = c.Ecole(ecoleDemo);
            var directeur = await CompteAsync(c, ecoleDemo, ecole, $"direction.{suffixe}@leslauriers.bj", "Direction", "Directeur", ct);
            var secretaire = await CompteAsync(c, ecoleDemo, ecole, $"secretariat.{suffixe}@leslauriers.bj", "Secrétariat", "Secretaire", ct);
            var caissier = await CompteAsync(c, ecoleDemo, ecole, $"caisse.{suffixe}@leslauriers.bj", "Caisse", "Caissier", ct);

            var (annee, classes) = await ReferentielAsync(c, ecoleDemo, directeur, ct);
            await TarifsAsync(c, ecoleDemo, directeur, annee, ct);
            var eleves = await ElevesAsync(c, ecoleDemo, secretaire, classes, nombreEleves, indicatif, ct);
            await EncaissementsAsync(c, ecoleDemo, caissier, eleves, ct);
            await PersonnelAsync(c, ecoleDemo, directeur, nombreEnseignants, ct);
            c.Etat.Enregistrer();
            ContexteAmorcage.Journal($"{ecoleDemo} : {eleves.Count} élèves, {nombreEnseignants} enseignants.");
        }
    }

    private static async Task<Session> CompteAsync(ContexteAmorcage c, string ecoleDemo, Guid ecole, string email, string fonction, string role, CancellationToken ct)
    {
        var nom = $"{fonction} {c.Jeu.Plateforme.GetProperty("ecoles").EnumerateArray().First(e => JeuLauriers.Texte(e, "id") == ecoleDemo).GetProperty("ville").GetString()}";
        c.Comptes.Add((email, nom, role, ecoleDemo));
        if (!c.Etat.Fait($"utilisateur:{email}"))
        {
            var id = await c.Api.PostAsync<Guid>("/api/identite/v1/utilisateurs", new { nom, email, motDePasseInitial = c.Options.MotDePasseComptes, role, telephone = (string?)null, ecoleId = ecole }, c.Admin, ct);
            c.Etat.Noter($"utilisateur:{email}", id);
        }

        return c.Compte(email, ecole);
    }

    /// <summary>Même année et mêmes classes que Calavi.</summary>
    private static async Task<(Guid Annee, Dictionary<string, Guid> Classes)> ReferentielAsync(ContexteAmorcage c, string ecoleDemo, Session directeur, CancellationToken ct)
    {
        const string Base = "/api/scolarite/v1";
        var jeu = c.Jeu.Scolarite.GetProperty("annees").EnumerateArray().Single(a => JeuLauriers.Texte(a, "statut") == "ouverte");
        var annees = await ContexteAmorcage.AttendreAsync(() => c.Api.GetAsync<JsonElement>($"{Base}/annees-scolaires", directeur, ct), e => (int)e.Statut is 401 or 403, ct);
        var ouverte = annees.EnumerateArray().FirstOrDefault(a => JeuLauriers.Texte(a, "statut") == "Ouverte");
        if (ouverte.ValueKind == JsonValueKind.Undefined)
        {
            await c.Api.PostAsync<Guid>($"{Base}/annees-scolaires", new
            {
                debut = JeuLauriers.Date(jeu, "debut"),
                fin = JeuLauriers.Date(jeu, "fin"),
                typePeriode = "Trimestre",
                periodes = jeu.GetProperty("periodes").EnumerateArray().Select(p => new { debut = JeuLauriers.Date(p, "debut"), fin = JeuLauriers.Date(p, "fin") }).ToList(),
            }, directeur, ct);
            ouverte = (await c.Api.GetAsync<JsonElement>($"{Base}/annees-scolaires", directeur, ct)).EnumerateArray().First(a => JeuLauriers.Texte(a, "statut") == "Ouverte");
        }

        var annee = ouverte.GetProperty("id").GetGuid();
        c.Etat.Noter($"annee:{ecoleDemo}", annee);
        var existantes = (await c.Api.GetAsync<JsonElement>($"{Base}/classes?anneeScolaireId={annee}", directeur, ct))
            .EnumerateArray().ToDictionary(x => JeuLauriers.Texte(x, "nom"), x => x.GetProperty("id").GetGuid(), StringComparer.Ordinal);
        var classes = new Dictionary<string, Guid>(StringComparer.Ordinal);
        foreach (var classe in c.Jeu.Scolarite.GetProperty("classes").EnumerateArray())
        {
            var nom = JeuLauriers.Texte(classe, "nom");
            if (!existantes.TryGetValue(nom, out var id))
            {
                id = await c.Api.PostAsync<Guid>($"{Base}/classes", new
                {
                    anneeScolaireId = annee,
                    niveau = Correspondances.Niveau(JeuLauriers.Texte(classe, "niveau")),
                    serie = JeuLauriers.TexteOuNull(classe, "serie"),
                    nom,
                    capacite = classe.GetProperty("capacite").GetInt32(),
                }, directeur, ct);
            }

            classes[JeuLauriers.Texte(classe, "id")] = id;
        }

        return (annee, classes);
    }

    private static async Task TarifsAsync(ContexteAmorcage c, string ecoleDemo, Session directeur, Guid annee, CancellationToken ct)
    {
        foreach (var grille in c.Jeu.Finance.GetProperty("grilles").EnumerateArray().Where(g => JeuLauriers.Texte(g, "statut") == "publiee"))
        {
            var frais = EtapeTarifs.Frais(grille.GetProperty("lignes"));
            foreach (var niveau in grille.GetProperty("niveaux").EnumerateArray().Select(n => Correspondances.Niveau(n.GetString()!)))
            {
                var cle = $"grille:{ecoleDemo}:{niveau}";
                if (c.Etat.Fait(cle))
                {
                    continue;
                }

                var chemin = $"/api/finance/v1/grilles-tarifaires/{annee}/{niveau}";
                // Finance apprend l'année et les niveaux par événements : on attend qu'ils soient arrivés.
                await ContexteAmorcage.AttendreAsync(
                    async () =>
                    {
                        await c.Api.PutAsync(chemin, new { frais }, directeur, ct);
                        return true;
                    },
                    e => (int)e.Statut == 404 || e.Contient("annee"),
                    ct);
                await c.Api.PostAsync<Guid>($"{chemin}/publication", null, directeur, ct);
                c.Etat.NoterFait(cle);
            }
        }
    }

    /// <summary>
    /// Élèves répartis dans les classes au prorata de Calavi ; prénoms, noms, naissances et lieux recomposés
    /// à partir du jeu (graine fixe : une relance redonne les mêmes élèves).
    /// </summary>
    private static async Task<List<Guid>> ElevesAsync(
        ContexteAmorcage c, string ecoleDemo, Session secretaire, Dictionary<string, Guid> classes, int nombre, int indicatif, CancellationToken ct)
    {
        const string Base = "/api/scolarite/v1";
        var modeles = c.Jeu.Scolarite.GetProperty("eleves").EnumerateArray().Where(e => e.GetProperty("classeId").ValueKind == JsonValueKind.String).ToList();
        var noms = modeles.Select(e => JeuLauriers.Texte(e, "nom")).Distinct(StringComparer.Ordinal).ToList();
        var hasard = new Random(ecoleDemo.Length * 7919);
        var ids = new List<Guid>();
        for (var i = 0; i < nombre; i++)
        {
            var modele = modeles[i * modeles.Count / nombre];
            var autre = modeles[hasard.Next(modeles.Count)];
            var sexe = JeuLauriers.Texte(modele, "sexe");
            var prenoms = JeuLauriers.Texte(modeles.Where(e => JeuLauriers.Texte(e, "sexe") == sexe).ElementAt(hasard.Next(modeles.Count(e => JeuLauriers.Texte(e, "sexe") == sexe))), "prenoms");
            var nom = noms[hasard.Next(noms.Count)];
            var telephone = $"+229 01 {indicatif} {i / 100:00} {i % 100:00} {hasard.Next(10, 99)}";
            var cle = $"eleve:{ecoleDemo}:{i}";
            if (c.Etat.Id(cle) is not { } eleve)
            {
                var cree = await c.Api.PostAsync<JsonElement>($"{Base}/eleves", new
                {
                    nom,
                    prenoms,
                    sexe = sexe == "F" ? "Feminin" : "Masculin",
                    dateNaissance = JeuLauriers.Date(modele, "naissance"),
                    lieuNaissance = JeuLauriers.TexteOuNull(autre, "lieu"),
                    telephoneTuteur = telephone,
                }, secretaire, ct);
                eleve = cree.GetProperty("id").GetGuid();
                c.Etat.Noter(cle, eleve);
                await c.Api.PostAsync<Guid>($"{Base}/eleves/{eleve}/tuteurs", new { nom, prenoms = hasard.Next(2) == 0 ? "Paul" : "Mariam", telephone, lien = hasard.Next(2) == 0 ? "Pere" : "Mere" }, secretaire, ct);
            }

            if (!c.Etat.Fait($"{cle}:inscription"))
            {
                await c.Api.PostAsync<Guid>($"{Base}/inscriptions", new { eleveId = eleve, classeId = classes[JeuLauriers.Texte(modele, "classeId")] }, secretaire, ct);
                c.Etat.NoterFait($"{cle}:inscription");
            }

            ids.Add(eleve);
            if ((i + 1) % 50 == 0)
            {
                c.Etat.Enregistrer();
                ContexteAmorcage.Journal($"{ecoleDemo} : {i + 1} élèves");
            }
        }

        return ids;
    }

    /// <summary>Frais d'inscription réglés pour 9 élèves sur 10 (l'inscription est alors validée), puis la 1re tranche pour 3 sur 4.</summary>
    private static async Task EncaissementsAsync(ContexteAmorcage c, string ecoleDemo, Session caissier, List<Guid> eleves, CancellationToken ct)
    {
        const string Base = "/api/finance/v1";
        if (!c.Etat.Fait($"caisse:{ecoleDemo}"))
        {
            c.Etat.Noter($"caisse:{ecoleDemo}", await c.Api.PostAsync<Guid>($"{Base}/caisses/sessions", new { poste = "P01", fondInitial = 50_000 }, caissier, ct));
        }

        for (var i = 0; i < eleves.Count; i++)
        {
            var cle = $"encaissement:{ecoleDemo}:{i}";
            if (i % 10 == 9 || c.Etat.Fait(cle))
            {
                continue;
            }

            var solde = await ContexteAmorcage.AttendreQueAsync(
                () => c.Api.GetAsync<JsonElement>($"{Base}/eleves/{eleves[i]}/solde", caissier, ct),
                s => s.GetProperty("echeances").GetArrayLength() > 0,
                $"échéancier de l'élève {i} ({ecoleDemo})",
                ct);
            var echeances = solde.GetProperty("echeances").EnumerateArray().ToList();
            var montant = echeances.Take(i % 4 == 3 ? 1 : 2).Sum(e => e.GetProperty("montant").GetInt64()) - solde.GetProperty("paye").GetInt64();
            if (montant > 0)
            {
                await c.Api.PostAsync<JsonElement>(
                    $"{Base}/encaissements/especes",
                    new { saisieLe = DateTimeOffset.UtcNow, echeancierId = echeances[0].GetProperty("echeancierId").GetGuid(), montant },
                    caissier,
                    ct,
                    ContexteAmorcage.Cle(cle));
            }

            c.Etat.NoterFait(cle);
            if ((i + 1) % 50 == 0)
            {
                c.Etat.Enregistrer();
            }
        }
    }

    /// <summary>Enseignants titulaires (sans compte), salaires repris des enseignants de Calavi.</summary>
    private static async Task PersonnelAsync(ContexteAmorcage c, string ecoleDemo, Session directeur, int nombre, CancellationToken ct)
    {
        const string Base = "/api/rh/v1";
        var modeles = c.Jeu.Rh.GetProperty("employes").EnumerateArray().Where(e => JeuLauriers.Texte(e, "poste") == "Enseignant").ToList();
        var noms = c.Jeu.Scolarite.GetProperty("eleves").EnumerateArray().Select(e => JeuLauriers.Texte(e, "nom")).Distinct(StringComparer.Ordinal).ToList();
        var hasard = new Random(ecoleDemo.Length * 104729);
        for (var i = 0; i < nombre; i++)
        {
            var cle = $"employe:{ecoleDemo}:{i}";
            var modele = modeles[i % modeles.Count];
            var (prenoms, _) = Correspondances.Personne(JeuLauriers.Texte(modele, "nom"));
            if (c.Etat.Fait(cle))
            {
                continue;
            }

            var id = await c.Api.PostAsync<Guid>($"{Base}/employes", new
            {
                nom = noms[hasard.Next(noms.Count)].ToUpperInvariant(),
                prenoms,
                poste = "Enseignant",
                dateEmbauche = new DateOnly(2026, 9, 1).AddDays(-365 * hasard.Next(0, 6)),
                utilisateurId = (Guid?)null,
            }, directeur, ct);
            var contrat = modele.GetProperty("contrats").EnumerateArray().First();
            var vacation = JeuLauriers.Texte(contrat, "type") == "vacataire";
            await c.Api.PostAsync<Guid>($"{Base}/employes/{id}/contrats", new
            {
                type = vacation ? "Vacataire" : "Titulaire",
                debut = new DateOnly(2026, 9, 1),
                fin = (DateOnly?)null,
                salaireMensuel = vacation ? (long?)null : contrat.GetProperty("salaire").GetInt64(),
                tauxHoraire = vacation ? contrat.GetProperty("salaire").GetInt64() : (long?)null,
            }, directeur, ct);
            c.Etat.Noter(cle, id);
        }
    }
}
