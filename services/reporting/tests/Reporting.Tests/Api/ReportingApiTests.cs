using System.Net;
using System.Net.Http.Json;
using BuildingBlocks.Application.Documents;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;

namespace Reporting.Tests.Api;

public sealed class ReportingApiTests(ReportingApi api) : IClassFixture<ReportingApi>
{
    private const string Base = "/api/reporting/v1";
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Seul_le_demandeur_telecharge_son_export()
    {
        var ecole = Guid.CreateVersion7();
        var directeur = Guid.CreateVersion7();
        var demande = await api.Client(ecole, directeur, Roles.Directeur).PostAsJsonAsync($"{Base}/exports", new { type = "Effectifs" }, Ct);

        var parLeDemandeur = await api.Client(ecole, directeur, Roles.Directeur).GetAsync(demande.Headers.Location, Ct);
        var parUnAutre = await api.Client(ecole, Roles.Directeur).GetAsync(demande.Headers.Location, Ct);

        demande.StatusCode.ShouldBe(HttpStatusCode.Created);
        parLeDemandeur.StatusCode.ShouldBe(HttpStatusCode.OK);
        parLeDemandeur.Content.Headers.ContentType!.MediaType.ShouldBe(Fichier.Excel);
        parUnAutre.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Le_fondateur_consolide_les_ecoles_de_son_groupe_et_pas_les_autres()
    {
        var (ecole, soeur, etrangere) = (Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7());
        ReportingApi.Groupe.Ecoles.UnionWith([ecole, soeur]);
        var fondateur = api.Client(ecole, Roles.Fondateur);

        var groupe = await fondateur.GetAsync(new Uri($"{Base}/tableau-de-bord?ecoleIds={ecole}&ecoleIds={soeur}", UriKind.Relative), Ct);
        var hors = await fondateur.GetAsync(new Uri($"{Base}/tableau-de-bord?ecoleIds={ecole}&ecoleIds={etrangere}", UriKind.Relative), Ct);

        groupe.StatusCode.ShouldBe(HttpStatusCode.OK);
        hors.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        (await hors.CodeAsync()).ShouldBe("tableau.ecole-hors-groupe");
    }

    [Fact]
    public async Task Les_statistiques_du_ministere_sont_reservees_au_directeur()
    {
        var reponse = await api.Client(Guid.CreateVersion7(), Roles.Secretaire).GetAsync(new Uri($"{Base}/statistiques-ministere", UriKind.Relative), Ct);

        reponse.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }
}
