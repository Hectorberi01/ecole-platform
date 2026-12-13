using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using BuildingBlocks.Web.Api;
using Scolarite.Application.Eleves;
using Scolarite.Application.Eleves.Commands.ImporterEleves;

namespace Scolarite.Tests.Api;

public sealed class ScolariteApiTests(ScolariteApi api) : IClassFixture<ScolariteApi>
{
    private const string Base = "/api/scolarite/v1";
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task La_rentree_puis_la_creation_d_un_eleve_passent_par_l_api()
    {
        var ecole = Guid.CreateVersion7();
        await RentreeAsync(ecole);
        var secretaire = api.Client(ecole, Roles.Secretaire);

        var creation = await secretaire.PostAsJsonAsync($"{Base}/eleves", new { nom = "Houngbédji", prenoms = "Afi", sexe = "Feminin", dateNaissance = "2014-03-12" }, Ct);
        var eleve = await creation.Content.ReadFromJsonAsync<EleveCreeDto>(Ct);
        var recherche = await secretaire.GetAsync(new Uri($"{Base}/eleves?q=afi&taille=10", UriKind.Relative), Ct);
        var fiche = await secretaire.GetAsync(new Uri($"{Base}/eleves/{eleve!.Id}", UriKind.Relative), Ct);

        creation.StatusCode.ShouldBe(HttpStatusCode.Created);
        creation.Headers.Location!.ToString().ShouldBe($"{Base}/eleves/{eleve.Id}");
        recherche.EnTete(Reponses.EnTeteTotal).ShouldBe("1");
        fiche.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task La_direction_valide_une_inscription_sans_attendre_les_frais()
    {
        var ecole = Guid.CreateVersion7();
        var classe = await RentreeAsync(ecole);
        var secretaire = api.Client(ecole, Roles.Secretaire);
        var eleve = await (await secretaire.PostAsJsonAsync($"{Base}/eleves", new { nom = "Dossou", prenoms = "Koffi", sexe = "Masculin", dateNaissance = "2014-05-02" }, Ct))
            .Content.ReadFromJsonAsync<EleveCreeDto>(Ct);
        var inscription = await secretaire.PostAsJsonAsync($"{Base}/inscriptions", new { eleveId = eleve!.Id, classeId = classe }, Ct);
        inscription.StatusCode.ShouldBe(HttpStatusCode.Created);
        var id = inscription.Headers.Location!.ToString().Split('/')[^1];

        (await secretaire.PostAsync(new Uri($"{Base}/inscriptions/{id}/validation", UriKind.Relative), null, Ct)).StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        (await api.Client(ecole, Roles.Directeur).PostAsync(new Uri($"{Base}/inscriptions/{id}/validation", UriKind.Relative), null, Ct)).StatusCode.ShouldBe(HttpStatusCode.NoContent);

        var liste = await secretaire.GetFromJsonAsync<List<JsonElement>>($"{Base}/inscriptions", Ct);
        var lue = liste.ShouldHaveSingleItem();
        lue.GetProperty("id").GetGuid().ToString().ShouldBe(id);
        lue.GetProperty("statut").GetString().ShouldBe("Validee");
    }

    [Fact]
    public async Task Seule_la_secretaire_cree_un_eleve()
    {
        var reponse = await api.Client(Guid.CreateVersion7(), Roles.Directeur)
            .PostAsJsonAsync($"{Base}/eleves", new { nom = "Sossou", prenoms = "Awa", sexe = "Feminin", dateNaissance = "2014-03-12" }, Ct);

        reponse.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Un_parent_ne_voit_pas_la_fiche_d_un_enfant_qui_n_est_pas_le_sien()
    {
        var parent = api.Client(Guid.CreateVersion7(), Guid.CreateVersion7(), [Guid.CreateVersion7()], Roles.Parent);

        var reponse = await parent.GetAsync(new Uri($"{Base}/eleves/{Guid.CreateVersion7()}", UriKind.Relative), Ct);

        reponse.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        (await reponse.CodeAsync()).ShouldBe("acces.refuse");
    }

    [Fact]
    public async Task L_import_multipart_donne_un_rapport_consultable()
    {
        var ecole = Guid.CreateVersion7();
        await RentreeAsync(ecole);
        var secretaire = api.Client(ecole, Roles.Secretaire);
        var lignes = "Nom;Prenoms;Sexe;DateNaissance;LieuNaissance;TelephoneTuteur\nSossou;Awa;F;12/03/2014;Cotonou;\nAdjovi;Marc;X;01/02/2014;Porto-Novo;\n";
        using var formulaire = new MultipartFormDataContent();
        var fichier = new ByteArrayContent(Encoding.UTF8.GetBytes(lignes));
        fichier.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        formulaire.Add(fichier, "fichier", "eleves.xlsx");

        var import = await secretaire.PostAsync(new Uri($"{Base}/imports/eleves", UriKind.Relative), formulaire, Ct);
        var rapport = await secretaire.GetFromJsonAsync<RapportImport>(import.Headers.Location, Ct);

        import.StatusCode.ShouldBe(HttpStatusCode.Created);
        rapport!.Crees.ShouldBe(1);
        rapport.Erreurs.ShouldHaveSingleItem().Ligne.ShouldBe(3);
    }

    [Fact]
    public async Task Un_transfert_inconnu_renvoie_404_avec_son_code()
    {
        var reponse = await api.Client(Guid.CreateVersion7(), Roles.Secretaire).GetAsync(new Uri($"{Base}/transferts/{Guid.CreateVersion7()}", UriKind.Relative), Ct);

        reponse.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await reponse.CodeAsync()).ShouldBe("transfert.introuvable");
    }

    private async Task<Guid> RentreeAsync(Guid ecole)
    {
        var directeur = api.Client(ecole, Roles.Directeur);
        var periodes = new[]
        {
            new { debut = "2026-09-01", fin = "2026-12-18" },
            new { debut = "2027-01-04", fin = "2027-03-26" },
            new { debut = "2027-04-06", fin = "2027-07-15" },
        };
        var annee = await directeur.PostAsJsonAsync($"{Base}/annees-scolaires", new { debut = "2026-09-01", fin = "2027-07-15", typePeriode = "Trimestre", periodes }, Ct);
        annee.StatusCode.ShouldBe(HttpStatusCode.Created);
        var anneeId = await annee.Content.ReadFromJsonAsync<Guid>(Ct);
        var classe = await directeur.PostAsJsonAsync($"{Base}/classes", new { anneeScolaireId = anneeId, niveau = "Sixieme", nom = "6e A", capacite = 40 }, Ct);
        classe.StatusCode.ShouldBe(HttpStatusCode.Created);
        return await classe.Content.ReadFromJsonAsync<Guid>(Ct);
    }
}
