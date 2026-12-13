using System.Text;
using BuildingBlocks.Adapters.Redis;
using BuildingBlocks.Adapters.Taches;
using BuildingBlocks.Application.Documents;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.IntegrationTests;

public sealed class AdaptateursTests(AdaptateursFixture fixture) : IClassFixture<AdaptateursFixture>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Le_limiteur_redis_refuse_au_dela_de_la_limite_par_cle()
    {
        var limiteur = fixture.Host.Services.GetRequiredService<ILimiteurDebit>();
        var cle = $"otp:{Guid.NewGuid()}";

        var resultats = new List<bool>();
        for (var i = 0; i < 4; i++)
        {
            resultats.Add(await limiteur.AutoriserAsync(cle, 3, TimeSpan.FromMinutes(1)));
        }

        resultats.ShouldBe([true, true, true, false]);
        (await limiteur.AutoriserAsync($"{cle}:autre", 3, TimeSpan.FromMinutes(1))).ShouldBeTrue();
    }

    [Fact]
    public async Task Le_stockage_minio_relit_le_fichier_et_cloisonne_les_ecoles()
    {
        var ecole = Guid.NewGuid();
        var autre = Guid.NewGuid();
        var chemin = $"documents/{ecole}/attestation.pdf";

        string cle;
        await using (var scope = fixture.Scope(ecole))
        {
            var stockage = scope.ServiceProvider.GetRequiredService<IStockageFichiers>();
            cle = await stockage.EnregistrerAsync(chemin, new MemoryStream(Encoding.UTF8.GetBytes("pdf")), "application/pdf", Ct);
            await using var relu = await stockage.OuvrirAsync(cle, Ct);
            relu.ShouldNotBeNull();
            (await new StreamReader(relu).ReadToEndAsync(Ct)).ShouldBe("pdf");
            (await stockage.OuvrirAsync($"documents/{ecole}/absent.pdf", Ct)).ShouldBeNull();
            await Should.ThrowAsync<InvalidOperationException>(() =>
                stockage.EnregistrerAsync($"documents/{autre}/x.pdf", new MemoryStream([1]), "application/pdf", Ct));
        }

        await using var intrus = fixture.Scope(autre);
        (await intrus.ServiceProvider.GetRequiredService<IStockageFichiers>().OuvrirAsync(cle, Ct)).ShouldBeNull();
    }

    [Fact]
    public async Task Un_objet_du_bucket_verrouille_ne_peut_pas_etre_supprime()
    {
        var ecole = Guid.NewGuid();
        await using var scope = fixture.Scope(ecole);
        var cle = await scope.ServiceProvider.GetRequiredService<IStockageFichiers>()
            .EnregistrerAsync($"documents/{ecole}/bulletin.pdf", new MemoryStream([1, 2, 3]), "application/pdf", Ct);

        var client = scope.ServiceProvider.GetRequiredService<Minio.IMinioClient>();
        var stat = await client.StatObjectAsync(new Minio.DataModel.Args.StatObjectArgs().WithBucket("administratif").WithObject(cle), Ct);
        await Should.ThrowAsync<Exception>(() => client.RemoveObjectAsync(
            new Minio.DataModel.Args.RemoveObjectArgs().WithBucket("administratif").WithObject(cle).WithVersionId(stat.VersionId), Ct));
    }

    [Fact]
    public async Task Une_tache_par_ecole_s_execute_dans_le_contexte_de_chaque_ecole_active()
    {
        var ecoles = new[] { Guid.NewGuid(), Guid.NewGuid() };
        await using (var scope = fixture.Scope())
        {
            var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
            foreach (var ecole in ecoles)
            {
                await db.Database.ExecuteSqlAsync($"INSERT INTO ecoles_actives (ecole_id, vue_le) VALUES ({ecole}, SYSDATETIMEOFFSET())", Ct);
            }
        }

        var echecs = await fixture.Host.Services.GetRequiredService<IExecuteurTaches>().ExecuterAsync("noter-ecole", DateTimeOffset.UtcNow, Ct);

        echecs.ShouldBe(0);
        NoterEcoleHandler.Vues.ShouldContain(ecoles[0]);
        NoterEcoleHandler.Vues.ShouldContain(ecoles[1]);
    }

    [Fact]
    public async Task Quartz_declenche_les_taches_sur_le_magasin_sql_server()
    {
        (await MessagingFixture.EventuallyAsync(() => Task.FromResult(!AdaptateursFixture.Battements.IsEmpty), TimeSpan.FromSeconds(20))).ShouldBeTrue();

        await using var scope = fixture.Scope();
        var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
        var instances = await db.Database.SqlQueryRaw<int>("SELECT COUNT(*) AS Value FROM qrtz_scheduler_state").SingleAsync(Ct);
        instances.ShouldBe(1);
    }
}
