using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using BuildingBlocks.Web.Auth;
using Finance.Application.Queries.GetCompteEleve;
using Scolarite.Application.Eleves;

namespace Ecole.EndToEnd.Tests;

/// <summary>Parcours témoin : enregistrement de l'élève dans Scolarite -> outbox -> Kafka -> inbox Finance -> compte élève.</summary>
public sealed class ParcoursTemoinTests(PlatformFixture platform) : IClassFixture<PlatformFixture>
{
    [Fact]
    public async Task L_enregistrement_d_un_eleve_ouvre_son_compte_dans_finance_sous_une_trace_unique()
    {
        var tenant = Guid.CreateVersion7();
        var traceId = ActivityTraceId.CreateRandom();
        using var secretaire = platform.Client(platform.Scolarite, tenant, EcoleRoles.Secretaire);
        using var caissier = platform.Client(platform.Finance, tenant, EcoleRoles.Caissier);

        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/scolarite/v1/eleves")
        {
            Content = JsonContent.Create(new { nom = "Houngbédji", prenoms = "Afiavi", sexe = "Feminin", dateNaissance = "2014-03-12" }),
        };
        request.Headers.Add("traceparent", $"00-{traceId}-{ActivitySpanId.CreateRandom()}-01");
        var created = await secretaire.SendAsync(request, TestContext.Current.CancellationToken);

        created.StatusCode.ShouldBe(HttpStatusCode.Created);
        var eleve = (await created.Content.ReadFromJsonAsync<EleveCreeDto>(TestContext.Current.CancellationToken))!;
        eleve.Matricule.ShouldStartWith($"ELV-{DateTime.UtcNow.Year}-");

        var compte = await WaitForCompteAsync(caissier, eleve.Id);
        compte.EleveId.ShouldBe(eleve.Id);
        compte.Matricule.ShouldBe(eleve.Matricule);
        compte.Solde.ShouldBe(new MontantDto(0, "XOF"));

        var trace = platform.Activities.Where(a => a.TraceId == traceId).Select(a => a.OperationName).ToList();
        trace.ShouldContain("scolarite.eleve.v1 publish");
        trace.ShouldContain("scolarite.eleve.v1 process");
    }

    [Fact]
    public async Task Une_autre_ecole_ne_voit_pas_le_compte()
    {
        var tenantA = Guid.CreateVersion7();
        var eleve = await EnregistrerAsync(tenantA, "Dossou", "Koffi");
        using var caissierA = platform.Client(platform.Finance, tenantA, EcoleRoles.Caissier);
        await WaitForCompteAsync(caissierA, eleve.Id);

        using var caissierB = platform.Client(platform.Finance, Guid.CreateVersion7(), EcoleRoles.Caissier);
        var response = await caissierB.GetAsync(new Uri($"/api/finance/v1/comptes-eleves/{eleve.Id}", UriKind.Relative), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Un_parent_n_accede_pas_aux_comptes_de_la_caisse()
    {
        using var parent = platform.Client(platform.Finance, Guid.CreateVersion7(), EcoleRoles.Parent);

        var response = await parent.GetAsync(new Uri($"/api/finance/v1/comptes-eleves/{Guid.CreateVersion7()}", UriKind.Relative), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Un_enregistrement_sans_jeton_est_refuse()
    {
        var response = await platform.Scolarite.CreateClient().PostAsJsonAsync(
            "/api/scolarite/v1/eleves", new { nom = "X", prenoms = "Y", sexe = "Masculin", dateNaissance = "2014-01-01" }, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Un_enregistrement_invalide_renvoie_un_probleme_de_validation()
    {
        using var secretaire = platform.Client(platform.Scolarite, Guid.CreateVersion7(), EcoleRoles.Secretaire);

        var response = await secretaire.PostAsJsonAsync("/api/scolarite/v1/eleves", new { nom = "", prenoms = "Y", sexe = "Masculin", dateNaissance = "2014-01-01" }, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)).ShouldContain("Nom");
    }

    private async Task<EleveCreeDto> EnregistrerAsync(Guid tenant, string nom, string prenoms)
    {
        using var secretaire = platform.Client(platform.Scolarite, tenant, EcoleRoles.Secretaire);
        var response = await secretaire.PostAsJsonAsync("/api/scolarite/v1/eleves", new { nom, prenoms, sexe = "Masculin", dateNaissance = "2013-06-01" }, TestContext.Current.CancellationToken);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<EleveCreeDto>(TestContext.Current.CancellationToken))!;
    }

    private static async Task<CompteEleveDto> WaitForCompteAsync(HttpClient client, Guid eleveId)
    {
        var deadline = DateTime.UtcNow.AddSeconds(30);
        while (DateTime.UtcNow < deadline)
        {
            var response = await client.GetAsync(new Uri($"/api/finance/v1/comptes-eleves/{eleveId}", UriKind.Relative), TestContext.Current.CancellationToken);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                return (await response.Content.ReadFromJsonAsync<CompteEleveDto>(TestContext.Current.CancellationToken))!;
            }

            await Task.Delay(250, TestContext.Current.CancellationToken);
        }

        throw new TimeoutException("Le compte élève n'a pas été créé par Finance.");
    }
}
