using System.Security.Cryptography;
using System.Text.Json;

namespace Identite.Tests.Api;

/// <summary>Clé de signature en configuration : même kid publié d'un démarrage à l'autre, ancienne clé publiée pendant la rotation.</summary>
public sealed class ClesSignatureTests(ApiFactory api) : IClassFixture<ApiFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task La_cle_configuree_survit_au_redemarrage_et_la_precedente_reste_publiee()
    {
        using var actuelle = RSA.Create(2048);
        using var precedente = RSA.Create(2048);
        var cle = Convert.ToBase64String(actuelle.ExportPkcs8PrivateKey());
        var ancienne = Convert.ToBase64String(precedente.ExportPkcs8PrivateKey());

        var premier = await KidsAsync(cle, null);
        var second = await KidsAsync(cle, null);
        var rotation = await KidsAsync(cle, ancienne);

        premier.ShouldHaveSingleItem();
        second.ShouldBe(premier);
        rotation.Count.ShouldBe(2);
        rotation.ShouldContain(premier[0]);
    }

    [Fact]
    public async Task Une_cle_au_format_PKCS1_donne_le_meme_kid_qu_en_PKCS8()
    {
        using var rsa = RSA.Create(2048);

        var pkcs8 = await KidsAsync(Convert.ToBase64String(rsa.ExportPkcs8PrivateKey()), null);
        var pkcs1 = await KidsAsync(Convert.ToBase64String(rsa.ExportRSAPrivateKey()), null);

        pkcs1.ShouldBe(pkcs8);
    }

    private async Task<List<string>> KidsAsync(string cle, string? precedente)
    {
        using var hote = api.WithWebHostBuilder(b =>
        {
            b.UseSetting("Identite:Signature:Cle", cle);
            if (precedente is not null)
            {
                b.UseSetting("Identite:Signature:ClePrecedente", precedente);
            }
        });
        var jwks = await hote.CreateClient().GetStringAsync(new Uri("/.well-known/jwks", UriKind.Relative), Ct);
        return JsonDocument.Parse(jwks).RootElement.GetProperty("keys").EnumerateArray().Select(k => k.GetProperty("kid").GetString()!).ToList();
    }
}
