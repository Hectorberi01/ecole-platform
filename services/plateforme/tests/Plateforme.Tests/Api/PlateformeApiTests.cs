using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using BuildingBlocks.Web.Api;

namespace Plateforme.Tests.Api;

public sealed class PlateformeApiTests(PlateformeApi api) : IClassFixture<PlateformeApi>
{
    private const string Base = "/api/plateforme/v1";
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task L_administrateur_cree_et_liste_les_ecoles_clientes()
    {
        var admin = api.Client(Guid.CreateVersion7(), Roles.AdminPlateforme);

        var creation = await CreerEcoleAsync(admin, "Collège Le Phare");
        var liste = await admin.GetAsync(new Uri($"{Base}/ecoles-clientes?q=Phare&taille=10", UriKind.Relative), Ct);

        creation.Headers.Location!.ToString().ShouldStartWith($"{Base}/ecoles-clientes/");
        liste.StatusCode.ShouldBe(HttpStatusCode.OK);
        int.Parse(liste.EnTete(Reponses.EnTeteTotal)!, System.Globalization.CultureInfo.InvariantCulture).ShouldBeGreaterThanOrEqualTo(1);
    }

    [Fact]
    public async Task If_match_protege_contre_une_modification_concurrente()
    {
        var admin = api.Client(Guid.CreateVersion7(), Roles.AdminPlateforme);
        var creation = await CreerEcoleAsync(admin, "Les Étoiles");
        var ecole = await creation.Content.ReadFromJsonAsync<Guid>(Ct);
        var version = creation.Headers.ETag!.Tag;

        using var essai = Requete(HttpMethod.Post, $"{Base}/ecoles-clientes/{ecole}/essai", new { jours = 30 }, ifMatch: version);
        var reponse = await admin.SendAsync(essai, Ct);
        using var perime = Requete(HttpMethod.Post, $"{Base}/ecoles-clientes/{ecole}/essai", new { jours = 15 }, ifMatch: version);
        var conflit = await admin.SendAsync(perime, Ct);

        reponse.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        reponse.Headers.ETag!.Tag.ShouldNotBe(version);
        conflit.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await conflit.CodeAsync()).ShouldBe("concurrence.version-perimee");
    }

    [Fact]
    public async Task Le_directeur_achete_un_pack_sms_pour_son_ecole_et_pas_la_secretaire()
    {
        var admin = api.Client(Guid.CreateVersion7(), Roles.AdminPlateforme);
        var ecole = await (await CreerEcoleAsync(admin, "Cours Saint-Michel")).Content.ReadFromJsonAsync<Guid>(Ct);

        var refus = await api.Client(ecole, Roles.Secretaire).PostAsJsonAsync($"{Base}/credits-sms/achats", new { credits = 1000, prix = 15000 }, Ct);
        var achat = await api.Client(ecole, Roles.Directeur).PostAsJsonAsync($"{Base}/credits-sms/achats", new { credits = 1000, prix = 15000 }, Ct);
        var consommation = await api.Client(ecole, Roles.Directeur).GetFromJsonAsync<JsonElement>($"{Base}/consommation", Ct);

        refus.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        achat.StatusCode.ShouldBe(HttpStatusCode.NoContent);
        consommation.ValueKind.ShouldBe(JsonValueKind.Object);
        (await api.Client(ecole, Roles.Fondateur).GetAsync(new Uri($"{Base}/consommation", UriKind.Relative), Ct)).StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Tout_le_personnel_ouvre_un_ticket()
    {
        var reponse = await api.Client(Guid.CreateVersion7(), Roles.Enseignant).PostAsJsonAsync($"{Base}/tickets", new { sujet = "Notes", message = "La saisie bloque." }, Ct);

        reponse.StatusCode.ShouldBe(HttpStatusCode.Created);
    }

    [Fact]
    public async Task Une_requete_invalide_donne_un_probleme_de_validation()
    {
        var reponse = await api.Client(Guid.CreateVersion7(), Roles.AdminPlateforme).PostAsJsonAsync($"{Base}/ecoles-clientes", new { nom = string.Empty }, Ct);

        reponse.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await reponse.CodeAsync()).ShouldBe("requete.invalide");
    }

    private static Task<HttpResponseMessage> CreerEcoleAsync(HttpClient admin, string nom) =>
        admin.PostAsJsonAsync($"{Base}/ecoles-clientes", new { nom, ville = "Calavi", pays = "BJ", nomContact = "Hector", fonctionContact = "Fondateur", telephoneContact = "0197000001" }, Ct);

    private static HttpRequestMessage Requete(HttpMethod methode, string url, object corps, string ifMatch)
    {
        var requete = new HttpRequestMessage(methode, url) { Content = JsonContent.Create(corps) };
        requete.Headers.TryAddWithoutValidation("If-Match", ifMatch);
        return requete;
    }
}
