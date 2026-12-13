using System.Net;
using System.Net.Http.Json;
using BuildingBlocks.Application.Securite;
using Identite.Application.Sessions;

namespace Identite.Tests.Api;

/// <summary>Le job de migration crée l'administrateur initial, qui se connecte avec un jeton signé par OpenIddict.</summary>
public sealed class AmorcageApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task L_administrateur_initial_se_connecte_par_mot_de_passe()
    {
        var reponse = await factory.CreateClient().PostAsJsonAsync(
            "/api/identite/v1/auth/connexion",
            new { email = ApiFactory.EmailAdministrateur, motDePasse = ApiFactory.MotDePasseAdministrateur, appareilId = "test" },
            TestContext.Current.CancellationToken);

        reponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        var session = (await reponse.Content.ReadFromJsonAsync<SessionOuverte>(TestContext.Current.CancellationToken))!;
        session.Roles.ShouldContain(Roles.AdminPlateforme);
        session.EcoleId.ShouldBeNull();
        session.JetonAcces.ShouldNotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Un_mauvais_mot_de_passe_est_refuse()
    {
        var reponse = await factory.CreateClient().PostAsJsonAsync(
            "/api/identite/v1/auth/connexion",
            new { email = ApiFactory.EmailAdministrateur, motDePasse = "mauvais-mot-de-passe", appareilId = "test" },
            TestContext.Current.CancellationToken);

        reponse.IsSuccessStatusCode.ShouldBeFalse();
    }
}
