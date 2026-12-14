using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using BuildingBlocks.Web.Webhooks;
using Finance.Api.Webhooks;
using Finance.Tests.Application.Fakes;

namespace Finance.Tests.Api;

public sealed class FinanceApiTests(FinanceApi api) : IClassFixture<FinanceApi>
{
    private const string Base = "/api/finance/v1";
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task La_grille_se_saisit_en_brouillon_puis_se_publie()
    {
        var comptable = api.Client(Guid.CreateVersion7(), Roles.Comptable);
        var annee = Guid.CreateVersion7();
        var url = $"{Base}/grilles-tarifaires/{annee}/Sixieme";
        var grille = new { frais = new[] { new { type = "Inscription", libelle = "Inscription", montant = 25_000, nombreEcheances = 1 } } };

        (await comptable.PutAsJsonAsync(url, grille, Ct)).StatusCode.ShouldBe(HttpStatusCode.OK);
        (await comptable.PutAsJsonAsync(url, grille, Ct)).StatusCode.ShouldBe(HttpStatusCode.OK);
        var publication = await comptable.PostAsync(new Uri($"{url}/publication", UriKind.Relative), null, Ct);
        var seconde = await comptable.PostAsync(new Uri($"{url}/publication", UriKind.Relative), null, Ct);

        publication.StatusCode.ShouldBe(HttpStatusCode.OK);
        seconde.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        (await seconde.CodeAsync()).ShouldBe("grille.introuvable");
    }

    [Fact]
    public async Task L_encaissement_en_especes_exige_une_cle_d_idempotence()
    {
        var reponse = await api.Client(Guid.CreateVersion7(), Roles.Caissier)
            .PostAsJsonAsync($"{Base}/encaissements/especes", new { saisieLe = "2026-09-02T09:00:00Z", echeancierId = Guid.CreateVersion7(), montant = 10_000 }, Ct);

        reponse.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await reponse.CodeAsync()).ShouldBe("idempotence.cle-requise");
    }

    [Fact]
    public async Task Le_webhook_refuse_une_signature_invalide_et_accepte_une_signature_valide()
    {
        const string Secret = "secret-de-test-genere";
        using var hote = api.WithWebHostBuilder(b => b.UseSetting("Webhooks:MobileMoney:Mtn:Secret", Secret));
        var client = hote.CreateClient();
        var corps = JsonSerializer.SerializeToUtf8Bytes(new { paiementId = Guid.CreateVersion7(), reussi = true, referenceOperateur = "MTN-123" });

        var invalide = await Notifier(client, "mtn", corps, "00");
        var valide = await Notifier(client, "mtn", corps, SignatureWebhook.Calculer(Secret, corps));
        var inconnu = await Notifier(client, "orange", corps, SignatureWebhook.Calculer(Secret, corps));

        invalide.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        (await invalide.CodeAsync()).ShouldBe("webhook.signature-invalide");
        valide.StatusCode.ShouldBe(HttpStatusCode.OK);
        inconnu.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Le_webhook_fedapay_verifie_signature_et_horodatage()
    {
        const string Secret = "wh_sandbox_secret-de-test";
        using var hote = api.WithWebHostBuilder(b => b.UseSetting("MobileMoney:FedaPay:SecretWebhook", Secret));
        var client = hote.CreateClient();
        var corps = JsonSerializer.SerializeToUtf8Bytes(new
        {
            name = "transaction.approved",
            entity = new { id = 4321, reference = "trx_abc", status = "approved", custom_metadata = new { paiement_id = Guid.CreateVersion7() } },
        });
        var maintenant = FinanceDeTest.Maintenant.ToUnixTimeSeconds();
        var ancien = maintenant - 600;

        var valide = await NotifierFedaPay(client, corps, $"t={maintenant},s={SignatureFedaPay.Calculer(Secret, maintenant, corps)}");
        var falsifiee = await NotifierFedaPay(client, corps, $"t={maintenant},s={SignatureFedaPay.Calculer("autre", maintenant, corps)}");
        var perimee = await NotifierFedaPay(client, corps, $"t={ancien},s={SignatureFedaPay.Calculer(Secret, ancien, corps)}");

        valide.StatusCode.ShouldBe(HttpStatusCode.OK);
        falsifiee.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
        perimee.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task La_verification_d_un_recu_est_publique()
    {
        var reponse = await api.Anonyme().GetAsync(new Uri($"{Base}/recus/verification/jeton-inconnu", UriKind.Relative), Ct);

        reponse.StatusCode.ShouldNotBe(HttpStatusCode.Unauthorized);
        reponse.StatusCode.ShouldNotBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Un_parent_ne_voit_pas_le_solde_d_un_autre_eleve()
    {
        var parent = api.Client(Guid.CreateVersion7(), Guid.CreateVersion7(), [Guid.CreateVersion7()], Roles.Parent);

        var reponse = await parent.GetAsync(new Uri($"{Base}/eleves/{Guid.CreateVersion7()}/solde", UriKind.Relative), Ct);

        reponse.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    private static Task<HttpResponseMessage> NotifierFedaPay(HttpClient client, byte[] corps, string signature)
    {
        var requete = new HttpRequestMessage(HttpMethod.Post, $"{Base}/webhooks/fedapay") { Content = new ByteArrayContent(corps) };
        requete.Content.Headers.ContentType = new("application/json");
        requete.Headers.Add(SignatureFedaPay.EnTete, signature);
        return client.SendAsync(requete, Ct);
    }

    private static Task<HttpResponseMessage> Notifier(HttpClient client, string operateur, byte[] corps, string signature)
    {
        var requete = new HttpRequestMessage(HttpMethod.Post, $"{Base}/webhooks/mobile-money/{operateur}") { Content = new ByteArrayContent(corps) };
        requete.Content.Headers.ContentType = new("application/json");
        requete.Headers.Add("X-Signature", signature);
        return client.SendAsync(requete, Ct);
    }
}
