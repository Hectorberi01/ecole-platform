using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using BuildingBlocks.Web.Auth;
using Microsoft.AspNetCore.Hosting;
using Ecole.Gateway.Tenancy;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace Ecole.Gateway.Tests;

public sealed class GatewayTests(EchoServiceFixture echo) : IClassFixture<EchoServiceFixture>
{
    private static readonly Guid LesEtoiles = Guid.Parse("0193a5b0-7c1e-7a00-8000-000000000001");

    [Fact]
    public async Task Le_sous_domaine_designe_l_ecole_transmise_au_service()
    {
        using var client = Client(Gateway(), "http://les-etoiles.ecole.test");

        var body = await client.GetFromJsonAsync<EchoResponse>("/api/scolarite/v1/ping", TestContext.Current.CancellationToken);

        body.ShouldBe(new EchoResponse(LesEtoiles.ToString(), "/api/scolarite/v1/ping"));
    }

    [Fact]
    public async Task Une_ecole_inconnue_est_refusee()
    {
        using var client = Client(Gateway(), "http://inconnue.ecole.test");

        var response = await client.GetAsync(new Uri("/api/scolarite/v1/ping", UriKind.Relative), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task L_en_tete_est_accepte_en_developpement()
    {
        var tenant = Guid.CreateVersion7();
        using var client = Client(Gateway(acceptHeader: true));
        client.DefaultRequestHeaders.Add("X-Tenant-Id", tenant.ToString());

        var body = await client.GetFromJsonAsync<EchoResponse>("/api/scolarite/v1/ping", TestContext.Current.CancellationToken);

        body!.Tenant.ShouldBe(tenant.ToString());
    }

    [Fact]
    public async Task Un_en_tete_forge_par_le_client_n_est_jamais_transmis_hors_developpement()
    {
        using var client = Client(Gateway(acceptHeader: false));
        client.DefaultRequestHeaders.Add("X-Tenant-Id", Guid.CreateVersion7().ToString());

        var body = await client.GetFromJsonAsync<EchoResponse>("/api/scolarite/v1/ping", TestContext.Current.CancellationToken);

        body!.Tenant.ShouldBeNull();
    }

    [Fact]
    public async Task Une_route_metier_exige_un_jeton_et_transmet_l_ecole_du_jeton()
    {
        var factory = Gateway();
        using var anonyme = Client(factory);
        (await anonyme.GetAsync(new Uri("/api/scolarite/v1/eleves", UriKind.Relative), TestContext.Current.CancellationToken)).StatusCode.ShouldBe(HttpStatusCode.Unauthorized);

        using var authentifie = Client(factory);
        authentifie.DefaultRequestHeaders.Authorization = Bearer(factory, LesEtoiles);
        var body = await authentifie.GetFromJsonAsync<EchoResponse>("/api/scolarite/v1/eleves", TestContext.Current.CancellationToken);

        body.ShouldBe(new EchoResponse(LesEtoiles.ToString(), "/api/scolarite/v1/eleves"));
    }

    [Fact]
    public async Task Un_jeton_d_une_autre_ecole_que_le_sous_domaine_est_refuse()
    {
        var factory = Gateway();
        using var client = Client(factory, "http://les-etoiles.ecole.test");
        client.DefaultRequestHeaders.Authorization = Bearer(factory, Guid.CreateVersion7());

        var response = await client.GetAsync(new Uri("/api/scolarite/v1/eleves", UriKind.Relative), TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Le_debit_est_limite_par_ecole()
    {
        using var client = Client(Gateway(permitLimit: 3), "http://les-etoiles.ecole.test");

        var statuses = new List<HttpStatusCode>();
        for (var i = 0; i < 4; i++)
        {
            statuses.Add((await client.GetAsync(new Uri("/api/scolarite/v1/ping", UriKind.Relative), TestContext.Current.CancellationToken)).StatusCode);
        }

        statuses.ShouldBe([HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.TooManyRequests]);
    }

    [Fact]
    public async Task Une_route_publique_passe_sans_jeton_avec_un_debit_renforce()
    {
        using var client = Client(Gateway(services: ["scolarite", "finance"], publicPermitLimit: 2));

        var statuses = new List<HttpStatusCode>();
        for (var i = 0; i < 3; i++)
        {
            statuses.Add((await client.GetAsync(new Uri("/api/finance/v1/recus/verification/abc", UriKind.Relative), TestContext.Current.CancellationToken)).StatusCode);
        }

        statuses.ShouldBe([HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.TooManyRequests]);
        (await client.GetAsync(new Uri("/api/finance/v1/paiements/abc", UriKind.Relative), TestContext.Current.CancellationToken)).StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Derriere_le_proxy_le_debit_public_suit_l_ip_du_client()
    {
        var factory = Gateway(services: ["scolarite", "finance"], publicPermitLimit: 2).WithWebHostBuilder(b => b.UseSetting("Gateway:DerriereProxy", "true"));
        using var client = Client(factory);

        async Task<HttpStatusCode> Verifier(string ip)
        {
            using var requete = new HttpRequestMessage(HttpMethod.Get, "/api/finance/v1/recus/verification/abc");
            requete.Headers.Add("X-Forwarded-For", ip);
            requete.Headers.Add("X-Forwarded-Proto", "https");
            return (await client.SendAsync(requete, TestContext.Current.CancellationToken)).StatusCode;
        }

        HttpStatusCode[] statuts = [await Verifier("41.85.1.1"), await Verifier("41.85.1.1"), await Verifier("41.85.1.1"), await Verifier("41.85.2.2")];

        statuts.ShouldBe([HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.TooManyRequests, HttpStatusCode.OK]);
    }

    [Fact]
    public async Task Une_ecole_suspendue_est_refusee_avec_un_code_explicite()
    {
        var factory = Gateway().WithWebHostBuilder(b => b.ConfigureTestServices(s => s.AddSingleton<IEtatEcoles>(new EcolesSuspenduesDeTest(LesEtoiles))));
        using var client = Client(factory, "http://les-etoiles.ecole.test");

        var reponse = await client.GetAsync(new Uri("/api/scolarite/v1/ping", UriKind.Relative), TestContext.Current.CancellationToken);

        reponse.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        (await reponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)).ShouldContain(EcolesSuspendues.CodeErreur);
        using var autre = Client(factory);
        autre.DefaultRequestHeaders.Authorization = Bearer(factory, Guid.CreateVersion7());
        (await autre.GetAsync(new Uri("/api/scolarite/v1/eleves", UriKind.Relative), TestContext.Current.CancellationToken)).StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Une_origine_autorisee_recoit_les_en_tetes_cors_et_les_autres_non()
    {
        var factory = Gateway().WithWebHostBuilder(b => b.UseSetting("Gateway:OriginesAutorisees:0", "https://app.ecole.test"));
        using var client = Client(factory);

        async Task<HttpResponseMessage> PreVol(string origine)
        {
            using var requete = new HttpRequestMessage(HttpMethod.Options, "/api/scolarite/v1/eleves");
            requete.Headers.Add("Origin", origine);
            requete.Headers.Add("Access-Control-Request-Method", "POST");
            requete.Headers.Add("Access-Control-Request-Headers", "authorization,content-type");
            return await client.SendAsync(requete, TestContext.Current.CancellationToken);
        }

        using var autorisee = await PreVol("https://app.ecole.test");
        using var inconnue = await PreVol("https://pirate.test");

        autorisee.Headers.GetValues("Access-Control-Allow-Origin").ShouldBe(["https://app.ecole.test"]);
        inconnue.Headers.Contains("Access-Control-Allow-Origin").ShouldBeFalse();
    }

    private sealed class EcolesSuspenduesDeTest(params Guid[] suspendues) : IEtatEcoles
    {
        public ValueTask<bool> EstSuspendueAsync(Guid ecole, CancellationToken cancellationToken) => ValueTask.FromResult(suspendues.Contains(ecole));
    }

    private WebApplicationFactory<AssemblyMarker> Gateway(bool acceptHeader = false, int permitLimit = 100, string[]? services = null, int publicPermitLimit = 100) =>
        new WebApplicationFactory<AssemblyMarker>().WithWebHostBuilder(b =>
        {
            b.UseEnvironment("Testing");
            var slugs = services ?? ["scolarite"];
            for (var i = 0; i < slugs.Length; i++)
            {
                b.UseSetting($"Gateway:Services:{i}", slugs[i]);
                b.UseSetting($"Gateway:Destinations:{slugs[i]}", echo.Address);
            }

            b.UseSetting("Gateway:RateLimit:PublicPermitLimit", publicPermitLimit.ToString(System.Globalization.CultureInfo.InvariantCulture));
            b.UseSetting("Gateway:BaseDomain", "ecole.test");
            b.UseSetting("Gateway:Tenants:les-etoiles", LesEtoiles.ToString());
            b.UseSetting("Gateway:AcceptTenantHeader", acceptHeader.ToString());
            b.UseSetting("Gateway:RateLimit:PermitLimit", permitLimit.ToString(System.Globalization.CultureInfo.InvariantCulture));
            b.UseSetting("Auth:DevSigningKey", "cle-de-developpement-des-tests-gateway-0123456789");
        });

    private static HttpClient Client(WebApplicationFactory<AssemblyMarker> factory, string baseAddress = "http://localhost") =>
        factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri(baseAddress) });

    private static AuthenticationHeaderValue Bearer(WebApplicationFactory<AssemblyMarker> factory, Guid tenant) =>
        new("Bearer", factory.Services.GetRequiredService<DevTokenIssuer>().Issue("u1", "Test", tenant, [EcoleRoles.Directeur]));
}
