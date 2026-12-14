using Ecole.Amorcage.Http;

namespace Ecole.Amorcage.Etapes;

/// <summary>
/// Compte de TEST : le fondateur de Calavi reçoit tous les rôles du personnel, devient enseignant (2nde C maths, 4e A français)
/// et père de Grâce et Prisca Akakpo, pour passer d'une interface à l'autre sans se reconnecter. Ne pas reproduire en production.
/// </summary>
public sealed class EtapeCompteTest : IEtape
{
    private const string Rh = "/api/rh/v1";
    private const string Scolarite = "/api/scolarite/v1";
    private const string Telephone = "+229 01 97 00 10 01";
    private static readonly string[] Roles = ["Directeur", "Censeur", "Secretaire", "Caissier", "Comptable", "Enseignant", "Surveillant"];
    private static readonly (string Classe, string Matiere)[] Cours = [("c17", "MATH"), ("c13", "FRA")];
    private static readonly string[] Enfants = ["e367", "e135"];

    public string Nom => "Compte de test : le fondateur de Calavi a tous les rôles";

    public async Task ExecuterAsync(ContexteAmorcage c, CancellationToken ct)
    {
        var fondateur = c.Compte(EtapeComptes.Fondateur, c.Calavi);
        foreach (var role in Roles)
        {
            await EtapeComptes.CreerAsync(c, fondateur, $"compte-test:{role}", "Barthélemy Akakpo", EtapeComptes.Fondateur, role, Telephone, null, ct);
        }

        var compte = c.Etat.Requis($"utilisateur:{EtapeComptes.Fondateur}");
        var directeur = c.Compte(EtapeComptes.Directeur, c.Calavi);
        if (!c.Etat.Fait("compte-test:employe"))
        {
            var employe = await c.Api.PostAsync<Guid>($"{Rh}/employes", new
            {
                nom = "AKAKPO",
                prenoms = "Barthélemy",
                poste = "Enseignant",
                dateEmbauche = new DateOnly(2026, 9, 1),
                utilisateurId = compte,
            }, directeur, ct);
            await c.Api.PostAsync<Guid>($"{Rh}/employes/{employe}/contrats", new
            {
                type = "Vacataire",
                debut = new DateOnly(2026, 9, 1),
                fin = (DateOnly?)null,
                salaireMensuel = (long?)null,
                tauxHoraire = 2500L,
            }, directeur, ct);
            c.Etat.Noter("compte-test:employe", employe);
        }

        var censeur = c.Compte(EtapeComptes.Censeur, c.Calavi);
        foreach (var (classe, matiere) in Cours)
        {
            var cle = $"compte-test:affectation:{classe}:{matiere}";
            if (c.Etat.Fait(cle))
            {
                continue;
            }

            try
            {
                c.Etat.Noter(cle, await c.Api.PostAsync<Guid>($"{Rh}/affectations", new
                {
                    employeId = c.Etat.Requis("compte-test:employe"),
                    classeId = c.Etat.Requis($"classe:{classe}"),
                    matiere,
                    anneeScolaireId = c.Etat.Requis("annee:2026-2027"),
                }, censeur, ct));
            }
            catch (ErreurPasserelle e) when (e.Contient("affectation.matiere-deja-pourvue"))
            {
                ContexteAmorcage.Journal($"Compte de test : {matiere} déjà pourvue en {classe}, affectation ignorée.");
            }
        }

        // Le tuteur porte le téléphone du fondateur : Identité rattache les enfants à son compte (rôle parent).
        var secretaire = c.Compte(EtapeComptes.Secretaire, c.Calavi);
        foreach (var enfant in Enfants)
        {
            var cle = $"compte-test:tuteur:{enfant}";
            if (!c.Etat.Fait(cle))
            {
                c.Etat.Noter(cle, await c.Api.PostAsync<Guid>($"{Scolarite}/eleves/{c.Etat.Requis($"eleve:{enfant}")}/tuteurs", new
                {
                    nom = "Akakpo",
                    prenoms = "Barthélemy",
                    telephone = Telephone,
                    lien = "Pere",
                }, secretaire, ct));
            }
        }

        ContexteAmorcage.Journal("Compte de test prêt : se reconnecter avec le fondateur pour voir tous ses rôles.");
    }
}
