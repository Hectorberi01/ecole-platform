using BuildingBlocks.Application.Concurrence;
using BuildingBlocks.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.IntegrationTests;

/// <summary>Concurrence optimiste sur la colonne rowversion.</summary>
public sealed class ConcurrenceTests(MessagingFixture fixture) : IClassFixture<MessagingFixture>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Deux_modifications_concurrentes_la_seconde_est_refusee()
    {
        var (tenant, id) = await CreerAsync();
        await using var premier = fixture.ScopeFor(tenant);
        await using var second = fixture.ScopeFor(tenant);
        var a = await Charger(premier, id);
        var b = await Charger(second, id);

        a.Renommer("Maths 1");
        await premier.ServiceProvider.GetRequiredService<TestDbContext>().SaveChangesAsync(Ct);
        b.Renommer("Maths 2");

        await Should.ThrowAsync<ConflitDeVersionException>(() => second.ServiceProvider.GetRequiredService<TestDbContext>().SaveChangesAsync(Ct));
    }

    [Fact]
    public async Task If_match_perime_est_refuse_des_le_chargement_et_la_bonne_version_donne_un_nouvel_etag()
    {
        var (tenant, id) = await CreerAsync();
        ulong version;
        await using (var lecture = fixture.ScopeFor(tenant))
        {
            var db = lecture.ServiceProvider.GetRequiredService<TestDbContext>();
            version = await db.Cours.Where(c => c.Id == id).Select(c => EF.Property<ulong>(c, ConcurrenceInterceptor.Colonne)).SingleAsync(Ct);
        }

        await using (var perime = fixture.ScopeFor(tenant))
        {
            perime.ServiceProvider.GetRequiredService<VersionAttendue>().Exiger(id, version + 1000);
            await Should.ThrowAsync<ConflitDeVersionException>(() => Charger(perime, id));
        }

        await using var juste = fixture.ScopeFor(tenant);
        var attendue = juste.ServiceProvider.GetRequiredService<VersionAttendue>();
        attendue.Exiger(id, version);
        (await Charger(juste, id)).Renommer("Maths renommé");
        await juste.ServiceProvider.GetRequiredService<TestDbContext>().SaveChangesAsync(Ct);

        attendue.Obtenue.ShouldNotBeNull();
        attendue.Obtenue.ShouldNotBe(version);
    }

    private async Task<(Guid Tenant, Guid Id)> CreerAsync()
    {
        var tenant = Guid.CreateVersion7();
        await using var scope = fixture.ScopeFor(tenant);
        var db = scope.ServiceProvider.GetRequiredService<TestDbContext>();
        var cours = Cours.Creer(tenant, "Maths");
        db.Cours.Add(cours);
        await db.SaveChangesAsync(Ct);
        return (tenant, cours.Id);
    }

    private static Task<Cours> Charger(AsyncServiceScope scope, Guid id) =>
        scope.ServiceProvider.GetRequiredService<TestDbContext>().Cours.SingleAsync(c => c.Id == id, Ct);
}
