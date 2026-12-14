using System.Text.Json;
using Ecole.Amorcage.Http;
using Ecole.Amorcage.Jeu;

namespace Ecole.Amorcage.Etapes;

/// <summary>
/// Comptes du personnel : le fondateur du groupe (créé par l'administrateur plateforme dans les 3 écoles),
/// puis, à Calavi, la direction, l'administration et le personnel du jeu RH qui utilise l'application.
/// </summary>
public sealed class EtapeComptes : IEtape
{
    public const string Fondateur = "fondateur@leslauriers.bj";
    public const string Directeur = "directeur@leslauriers.bj";
    public const string Censeur = "censeur@leslauriers.bj";
    public const string Secretaire = "secretariat@leslauriers.bj";
    public const string Caissier = "caisse@leslauriers.bj";
    public const string Comptable = "comptabilite@leslauriers.bj";

    private const string Utilisateurs = "/api/identite/v1/utilisateurs";

    public string Nom => "Identité : comptes du personnel";

    /// <summary>E-mail du compte d'un employé du jeu RH (comptes connus, sinon prenom.nom@leslauriers.bj).</summary>
    public static string EmailEmploye(JsonElement employe) => JeuLauriers.Texte(employe, "nom") switch
    {
        "Carine Fagla" => Secretaire,
        "Prisca Agossou" => Caissier,
        "Arnaud Codjia" => Comptable,
        var nom => Correspondances.Email(nom),
    };

    public async Task ExecuterAsync(ContexteAmorcage c, CancellationToken ct)
    {
        foreach (var ecole in JeuLauriers.EcolesDuGroupe)
        {
            // L'école arrive dans Identité par l'événement EcoleProvisionnee : on attend qu'elle existe.
            await ContexteAmorcage.AttendreAsync(
                () => CreerAsync(c, c.Admin, $"compte:{Fondateur}:{ecole}", "Barthélemy Akakpo", Fondateur, "Fondateur", "+229 01 97 00 10 01", c.Ecole(ecole), ct),
                e => e.Contient("ecole.introuvable"),
                ct);
        }

        var fondateur = c.Compte(Fondateur, c.Calavi);
        await CreerAsync(c, fondateur, $"compte:{Directeur}", "Clarisse Hounsou", Directeur, "Directeur", "+229 01 97 00 10 02", null, ct);
        await CreerAsync(c, fondateur, $"compte:{Censeur}", "Gildas Fagla", Censeur, "Censeur", "+229 01 97 00 10 03", null, ct);
        await CreerAsync(c, fondateur, $"compte:{Censeur}:enseignant", "Gildas Fagla", Censeur, "Enseignant", null, null, ct);

        var directeur = c.Compte(Directeur, c.Calavi);
        foreach (var employe in c.Jeu.Rh.GetProperty("employes").EnumerateArray().Where(e => JeuLauriers.Texte(e, "statut") == "actif"))
        {
            if (Correspondances.Poste(JeuLauriers.Texte(employe, "poste")).Role is { } role)
            {
                var email = EmailEmploye(employe);
                await CreerAsync(c, directeur, $"compte:{email}", JeuLauriers.Texte(employe, "nom"), email, role, JeuLauriers.TexteOuNull(employe, "telephone"), null, ct);
            }
        }

        ContexteAmorcage.Journal("Comptes du personnel prêts (mot de passe : COMPTES_MOT_DE_PASSE).");
    }

    internal static async Task<Guid> CreerAsync(ContexteAmorcage c, Session auteur, string cle, string nom, string email, string role, string? telephone, Guid? ecole, CancellationToken ct)
    {
        c.Comptes.Add((email, nom, role, ecole is { } e ? JeuLauriers.EcolesDuGroupe.First(x => c.Ecole(x) == e) : JeuLauriers.Calavi));
        if (c.Etat.Id(cle) is { } existant)
        {
            return existant;
        }

        var id = await c.Api.PostAsync<Guid>(Utilisateurs, new { nom, email, motDePasseInitial = c.Options.MotDePasseComptes, role, telephone, ecoleId = ecole }, auteur, ct);
        c.Etat.Noter(cle, id);
        c.Etat.Noter($"utilisateur:{email}", id);
        return id;
    }
}
