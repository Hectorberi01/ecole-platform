using System.Net;
using System.Net.Http.Json;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;

namespace Rh.Tests.Api;

public sealed class RhApiTests(RhApi api) : IClassFixture<RhApi>
{
    private const string Base = "/api/rh/v1";
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task De_l_embauche_au_bulletin_de_paie_en_pdf()
    {
        var ecole = Guid.CreateVersion7();
        var compte = Guid.CreateVersion7();
        var directeur = api.Client(ecole, Roles.Directeur);
        var embauche = await directeur.PostAsJsonAsync($"{Base}/employes", new { nom = "Sossou", prenoms = "Awa", poste = "Enseignant", dateEmbauche = "2026-09-01", utilisateurId = compte }, Ct);
        embauche.StatusCode.ShouldBe(HttpStatusCode.Created);
        var employe = await embauche.Content.ReadFromJsonAsync<Guid>(Ct);
        (await directeur.PostAsJsonAsync($"{Base}/employes/{employe}/contrats", new { type = "Titulaire", debut = "2026-09-01", salaireMensuel = 150_000 }, Ct)).StatusCode.ShouldBe(HttpStatusCode.Created);

        var preparation = await api.Client(ecole, Roles.Comptable).PostAsJsonAsync($"{Base}/periodes-paie", new { annee = 2026, mois = 10 }, Ct);
        var validation = await directeur.PostAsync(new Uri($"{Base}/periodes-paie/2026-10/validation", UriKind.Relative), null, Ct);
        var bulletin = await api.Client(ecole, compte, Roles.Enseignant).GetAsync(new Uri($"{Base}/moi/bulletins-paie/2026-10", UriKind.Relative), Ct);

        preparation.Headers.Location!.ToString().ShouldBe($"{Base}/periodes-paie/2026-10");
        validation.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        bulletin.StatusCode.ShouldBe(HttpStatusCode.OK);
        bulletin.Content.Headers.ContentType!.MediaType.ShouldBe("application/pdf");
    }

    [Fact]
    public async Task Un_mois_mal_ecrit_est_une_requete_invalide()
    {
        var reponse = await api.Client(Guid.CreateVersion7(), Roles.Directeur).PostAsync(new Uri($"{Base}/periodes-paie/octobre/validation", UriKind.Relative), null, Ct);

        reponse.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await reponse.CodeAsync()).ShouldBe("periode-paie.invalide");
    }

    [Fact]
    public async Task Le_censeur_n_embauche_pas()
    {
        var reponse = await api.Client(Guid.CreateVersion7(), Roles.Censeur)
            .PostAsJsonAsync($"{Base}/employes", new { nom = "Agbo", prenoms = "Rita", poste = "Surveillant", dateEmbauche = "2026-09-01" }, Ct);

        reponse.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }
}
