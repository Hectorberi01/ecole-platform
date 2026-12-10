using System.Net;
using System.Net.Http.Json;
using Identite.Api.Endpoints;
using Identite.Application.Sessions.Commands.ConnexionDev;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Identite.Tests.Api;

public sealed class DevTokenTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly Guid LesEtoiles = Guid.Parse("0193a5b0-7c1e-7a00-8000-000000000001");

    [Fact]
    public async Task La_connexion_factice_propose_l_ecole_et_les_roles_puis_emet_un_jeton_par_role()
    {
        using var client = DevFactory().CreateClient();

        var connexion = await client.PostAsJsonAsync("/api/identite/v1/dev/connexion", new { nom = "Awa Sossou", roles = new[] { "directeur", "enseignant" } }, TestContext.Current.CancellationToken);
        var session = (await connexion.Content.ReadFromJsonAsync<SessionDto>(TestContext.Current.CancellationToken))!;

        connexion.StatusCode.ShouldBe(HttpStatusCode.OK);
        session.Affiliations.Single().TenantId.ShouldBe(LesEtoiles);
        session.Affiliations.Single().Roles.ShouldBe(["directeur", "enseignant"]);

        var jeton = await client.PostAsJsonAsync("/api/identite/v1/dev/jeton", new JetonDevRequest(session.UtilisateurId, session.Nom, LesEtoiles, "enseignant"), TestContext.Current.CancellationToken);
        var token = new JsonWebToken((await jeton.Content.ReadFromJsonAsync<JetonDevResponse>(TestContext.Current.CancellationToken))!.AccessToken);

        token.GetClaim("tenant_id").Value.ShouldBe(LesEtoiles.ToString());
        token.GetClaim("role").Value.ShouldBe("enseignant");
    }

    [Fact]
    public async Task Les_routes_de_developpement_n_existent_pas_si_elles_sont_desactivees()
    {
        var response = await factory.CreateClient().PostAsJsonAsync("/api/identite/v1/dev/connexion", new { nom = "X", roles = new[] { "parent" } }, TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    private Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory<AssemblyMarker> DevFactory() => factory.WithWebHostBuilder(b =>
    {
        b.UseSetting("Auth:EnableDevTokens", "true");
        b.UseSetting("Auth:DevSigningKey", "cle-de-developpement-des-tests-identite-0123456789");
        b.UseSetting("Demo:Ecoles:0:TenantId", LesEtoiles.ToString());
        b.UseSetting("Demo:Ecoles:0:Slug", "les-etoiles");
        b.UseSetting("Demo:Ecoles:0:Nom", "Complexe Scolaire Les Étoiles — Abomey-Calavi");
    });
}
