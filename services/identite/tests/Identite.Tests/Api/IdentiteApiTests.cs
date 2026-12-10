using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain;
using BuildingBlocks.Testing;
using BuildingBlocks.Web.Api;
using Identite.Api.Endpoints;
using Identite.Application.Sessions;
using Identite.Application.Sessions.Commands.DemanderOtp;
using Identite.Domain.Comptes;
using Identite.Domain.Tenants;
using Identite.Tests.Application.Fakes;
using Microsoft.Extensions.DependencyInjection;

namespace Identite.Tests.Api;

public sealed class IdentiteApiTests(IdentiteApi api) : IClassFixture<IdentiteApi>
{
    private const string Base = "/api/identite/v1";
    private static readonly EcoleId LesEtoiles = new(Guid.CreateVersion7());
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Les_demandes_d_otp_sont_limitees_par_ip_et_par_numero()
    {
        var anonyme = api.Anonyme();
        async Task<HttpStatusCode> Demander(string ip, string telephone)
        {
            using var requete = new HttpRequestMessage(HttpMethod.Post, $"{Base}/auth/otp") { Content = JsonContent.Create(new { telephone }) };
            requete.Headers.Add("X-Forwarded-For", ip);
            using var reponse = await anonyme.SendAsync(requete, Ct);
            return reponse.StatusCode;
        }

        var ip = $"10.9.{Random.Shared.Next(255)}.{Random.Shared.Next(255)}";
        for (var i = 0; i < LimiteOtp.DemandesParIp; i++)
        {
            (await Demander(ip, $"+2290197{i:D6}")).ShouldBe(HttpStatusCode.OK);
        }

        (await Demander(ip, "+2290197999999")).ShouldBe(HttpStatusCode.TooManyRequests);

        var numero = "+2290197888888";
        for (var i = 0; i < LimiteOtp.DemandesParNumero; i++)
        {
            (await Demander($"10.8.0.{i}", numero)).ShouldBe(HttpStatusCode.OK);
        }

        (await Demander("10.8.0.99", numero)).ShouldBe(HttpStatusCode.TooManyRequests);
    }

    [Fact]
    public async Task Le_parcours_otp_est_public_et_ouvre_une_session()
    {
        var telephone = await AjouterParentAsync();
        var anonyme = api.Anonyme();

        var envoi = await anonyme.PostAsJsonAsync($"{Base}/auth/otp", new { telephone }, Ct);
        envoi.StatusCode.ShouldBe(HttpStatusCode.OK);
        var otp = await envoi.Content.ReadFromJsonAsync<OtpEnvoye>(Ct);

        var verification = await anonyme.PostAsJsonAsync($"{Base}/auth/otp/verification", new { demandeId = otp!.DemandeId, code = HacheurDeTest.CodeOtp, appareilId = "tel-1" }, Ct);

        verification.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await verification.Content.ReadFromJsonAsync<SessionOuverte>(Ct))!.EcoleId.ShouldBe(LesEtoiles.Value);
    }

    [Fact]
    public async Task Une_erreur_metier_est_un_probleme_avec_son_code()
    {
        var telephone = await AjouterParentAsync();
        var anonyme = api.Anonyme();
        var otp = await (await anonyme.PostAsJsonAsync($"{Base}/auth/otp", new { telephone }, Ct)).Content.ReadFromJsonAsync<OtpEnvoye>(Ct);

        var reponse = await anonyme.PostAsJsonAsync($"{Base}/auth/otp/verification", new { demandeId = otp!.DemandeId, code = "000000", appareilId = "tel-1" }, Ct);

        ((int)reponse.StatusCode).ShouldBeInRange(400, 422);
        (await reponse.CodeAsync()).ShouldStartWith("otp");
    }

    [Fact]
    public async Task Sans_jeton_la_reponse_est_401_avec_un_code()
    {
        var reponse = await api.Anonyme().GetAsync(new Uri($"{Base}/moi/contextes", UriKind.Relative), Ct);

        reponse.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        (await reponse.CodeAsync()).ShouldBe("authentification.requise");
    }

    [Fact]
    public async Task La_policy_du_role_refuse_la_secretaire()
    {
        var reponse = await api.Client(LesEtoiles.Value, Roles.Secretaire).PostAsync(new Uri($"{Base}/utilisateurs/{Guid.CreateVersion7()}/deblocage", UriKind.Relative), null, Ct);

        reponse.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        (await reponse.CodeAsync()).ShouldBe("acces.refuse");
    }

    [Fact]
    public async Task La_liste_des_utilisateurs_est_paginee_avec_le_total_en_en_tete()
    {
        var ecole = new EcoleId(Guid.CreateVersion7());
        await AjouterEcoleAsync(ecole);
        var fondateur = api.Client(ecole.Value, Roles.Fondateur);
        foreach (var email in new[] { "awa@ecole.bj", "kossi@ecole.bj" })
        {
            var personnel = await AjouterPersonnelAsync(email);
            var attribution = await fondateur.PostAsJsonAsync($"{Base}/utilisateurs/{personnel}/roles", new { role = "Enseignant" }, Ct);
            attribution.StatusCode.ShouldBe(HttpStatusCode.Created);
            attribution.Headers.Location!.ToString().ShouldStartWith($"{Base}/utilisateurs/{personnel}/roles/");
        }

        var page = await api.Client(ecole.Value, Roles.Directeur).GetAsync(new Uri($"{Base}/utilisateurs?page=1&taille=1", UriKind.Relative), Ct);

        page.StatusCode.ShouldBe(HttpStatusCode.OK);
        page.EnTete(Reponses.EnTeteTotal).ShouldBe("2");
        (await page.Content.ReadFromJsonAsync<JsonElement>(Ct)).GetArrayLength().ShouldBe(1);
    }

    [Fact]
    public async Task Une_attribution_inconnue_renvoie_404()
    {
        var personnel = await AjouterPersonnelAsync("inconnu@ecole.bj");

        var reponse = await api.Client(LesEtoiles.Value, Roles.Directeur).DeleteAsync(new Uri($"{Base}/utilisateurs/{personnel}/roles/{Guid.CreateVersion7()}", UriKind.Relative), Ct);

        reponse.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Le_document_openapi_decrit_les_routes_v1()
    {
        var document = await api.Anonyme().GetStringAsync(new Uri($"{Base}/openapi.json", UriKind.Relative), Ct);

        document.ShouldContain($"{Base}/auth/otp");
        document.ShouldContain($"{Base}/utilisateurs/{{id}}/roles");
    }

    private async Task<string> AjouterParentAsync()
    {
        var telephone = $"0197{Random.Shared.Next(100000, 999999)}";
        await AjouterEcoleAsync(LesEtoiles);
        await api.Dans(sp =>
        {
            var temps = sp.GetRequiredService<TimeProvider>();
            var parent = Utilisateur.CreerAvecTelephone(NomAffiche.Depuis("Koffi Houngbédji").Value, Telephone.Depuis(telephone).Value, temps);
            parent.RattacherEnfant(LesEtoiles, Guid.CreateVersion7(), temps);
            parent.ClearDomainEvents();
            sp.GetRequiredService<UtilisateursEnMemoire>().Add(parent);
            return Task.CompletedTask;
        });
        return telephone;
    }

    private async Task<Guid> AjouterPersonnelAsync(string email)
    {
        var id = Guid.Empty;
        await api.Dans(sp =>
        {
            var hache = MotDePasseHache.Depuis(sp.GetRequiredService<HacheurDeTest>().HacherMotDePasse("Secret-2026")).Value;
            var personnel = Utilisateur.CreerAvecEmail(NomAffiche.Depuis("Awa Sossou").Value, Email.Depuis(email).Value, hache, null, sp.GetRequiredService<TimeProvider>());
            personnel.ClearDomainEvents();
            sp.GetRequiredService<UtilisateursEnMemoire>().Add(personnel);
            id = personnel.Id.Value;
            return Task.CompletedTask;
        });
        return id;
    }

    private Task AjouterEcoleAsync(EcoleId id) => api.Dans(async sp =>
    {
        var ecoles = sp.GetRequiredService<EcolesEnMemoire>();
        if (await ecoles.GetAsync(id, CancellationToken.None) is null)
        {
            var ecole = Ecole.Creer(id, NomEcole.Depuis("Les Étoiles").Value, null, ParametresEcole.ParDefaut, sp.GetRequiredService<TimeProvider>());
            ecole.ClearDomainEvents();
            ecoles.Add(ecole);
        }
    });
}
