using System.Net;
using System.Text;
using System.Text.Json;
using BuildingBlocks.Domain;
using Finance.Application.Abstractions;
using Finance.Domain.Encaissement;
using Microsoft.Extensions.Configuration;

namespace Finance.Tests.Infrastructure;

/// <summary>Contrat HTTP de FedaPay rejoué sans réseau : transaction, jeton, envoi direct, relevé.</summary>
public sealed class PasserelleFedaPayTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task La_demande_cree_la_transaction_son_jeton_puis_l_envoie_au_telephone()
    {
        var fedapay = new FedaPayEnregistre();
        fedapay.Reponses["POST /v1/transactions"] = """{"v1/transaction":{"klass":"v1/transaction","id":4321,"reference":"trx_abc","status":"pending"}}""";
        fedapay.Reponses["POST /v1/transactions/4321/token"] = """{"token":"jeton-77","url":"https://process.fedapay.com/jeton-77"}""";
        fedapay.Reponses["POST /v1/transactions/mtn_open"] = """{"message":"sent"}""";
        var paiement = PaiementId.Nouveau();

        var accepte = await Passerelle(fedapay).DemanderPaiementAsync(paiement, Operateur.Mtn, NumeroMobileMoney.Depuis("0197001122").Value, Money.FromXof(25_000), Ct);

        accepte.ShouldBeTrue();
        fedapay.Appels.Select(a => a.Cle).ShouldBe(["POST /v1/transactions", "POST /v1/transactions/4321/token", "POST /v1/transactions/mtn_open"]);
        fedapay.Appels.ShouldAllBe(a => a.Autorisation == "Bearer sk_sandbox_test" && a.Hote == "sandbox-api.fedapay.com");
        using var creation = JsonDocument.Parse(fedapay.Appels[0].Corps);
        creation.RootElement.GetProperty("amount").GetInt64().ShouldBe(25_000);
        creation.RootElement.GetProperty("currency").GetProperty("iso").GetString().ShouldBe("XOF");
        creation.RootElement.GetProperty("custom_metadata").GetProperty("paiement_id").GetString().ShouldBe(paiement.Value.ToString());
        using var envoi = JsonDocument.Parse(fedapay.Appels[2].Corps);
        envoi.RootElement.GetProperty("token").GetString().ShouldBe("jeton-77");
        envoi.RootElement.GetProperty("phone_number").GetProperty("number").GetString().ShouldBe("+2290197001122");
    }

    [Fact]
    public async Task Un_refus_de_fedapay_n_envoie_rien_au_telephone()
    {
        var fedapay = new FedaPayEnregistre();
        fedapay.Reponses["POST /v1/transactions"] = """{"message":"Clé invalide"}""";
        fedapay.Echecs.Add("POST /v1/transactions");

        var accepte = await Passerelle(fedapay).DemanderPaiementAsync(PaiementId.Nouveau(), Operateur.Moov, NumeroMobileMoney.Depuis("0196001122").Value, Money.FromXof(5_000), Ct);

        accepte.ShouldBeFalse();
        fedapay.Appels.ShouldHaveSingleItem();
    }

    [Fact]
    public async Task Le_releve_ne_garde_que_les_transactions_approuvees_du_jour_portant_un_paiement()
    {
        var paiement = Guid.CreateVersion7();
        var fedapay = new FedaPayEnregistre();
        fedapay.Reponses["GET /v1/transactions"] = $$$"""
            {"v1/transactions":[
              {"id":1,"reference":"trx_ok","amount":25000,"status":"approved","created_at":"2026-09-10T09:00:00Z","approved_at":"2026-09-10T09:01:00Z","custom_metadata":{"paiement_id":"{{{paiement}}}"}},
              {"id":2,"reference":"trx_refus","amount":5000,"status":"declined","created_at":"2026-09-10T09:05:00Z","approved_at":null,"custom_metadata":{"paiement_id":"{{{Guid.CreateVersion7()}}}"}},
              {"id":3,"reference":"trx_autre","amount":1000,"status":"approved","created_at":"2026-09-10T09:06:00Z","approved_at":"2026-09-10T09:07:00Z","custom_metadata":{}},
              {"id":4,"reference":"trx_veille","amount":1000,"status":"approved","created_at":"2026-09-09T09:06:00Z","approved_at":"2026-09-09T09:07:00Z","custom_metadata":{"paiement_id":"{{{Guid.CreateVersion7()}}}"}}
            ],"meta":{"current_page":1}}
            """;

        var releve = await Passerelle(fedapay).ReleveAsync(new DateOnly(2026, 9, 10), Ct);

        releve.ShouldBe([new TransactionOperateur(paiement, "trx_ok", 25_000)]);
    }

    private static IPasserelleMobileMoney Passerelle(FedaPayEnregistre fedapay)
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["MobileMoney:FedaPay:CleSecrete"] = "sk_sandbox_test",
            ["MobileMoney:FedaPay:Environnement"] = "sandbox",
        }).Build();

        // Adaptateur interne au service : construit comme le ferait le conteneur.
        var type = typeof(AssemblyMarker).Assembly.GetType("Finance.Infrastructure.Adapters.MobileMoney.PasserelleFedaPay", throwOnError: true)!;
        return (IPasserelleMobileMoney)Activator.CreateInstance(type, new HttpClient(fedapay), configuration)!;
    }

    private sealed class FedaPayEnregistre : HttpMessageHandler
    {
        public Dictionary<string, string> Reponses { get; } = [];

        public HashSet<string> Echecs { get; } = [];

        public List<(string Cle, string Corps, string? Autorisation, string Hote)> Appels { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var cle = $"{request.Method} {request.RequestUri!.AbsolutePath}";
            var corps = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
            Appels.Add((cle, corps, request.Headers.Authorization?.ToString(), request.RequestUri.Host));
            var statut = Echecs.Contains(cle) ? HttpStatusCode.Unauthorized : Reponses.ContainsKey(cle) ? HttpStatusCode.OK : HttpStatusCode.NotFound;
            return new HttpResponseMessage(statut) { Content = new StringContent(Reponses.GetValueOrDefault(cle, "{}"), Encoding.UTF8, "application/json") };
        }
    }
}
