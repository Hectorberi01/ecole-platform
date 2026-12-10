using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Domain;
using BuildingBlocks.Messaging.Inbox;
using BuildingBlocks.Messaging.Kafka;
using BuildingBlocks.Tenancy;
using Finance.Contracts.V1;
using Identite.Contracts.V1;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Reporting.Application.Abstractions;
using Reporting.Domain.Projections;
using Reporting.Infrastructure.Persistence;
using Reporting.Infrastructure.Reconstructions;
using Reporting.Tests.Api;
using Scolarite.Contracts.V1;

namespace Reporting.Tests.Infrastructure;

/// <summary>Projections en base alimentées par les événements, et vue consolidée d'un groupe (Testcontainers).</summary>
public sealed class PersistanceTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static readonly DateTimeOffset Maintenant = new(2026, 10, 15, 8, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Les_evenements_alimentent_les_projections_de_l_ecole()
    {
        var ecole = Guid.CreateVersion7();
        var eleve = Guid.CreateVersion7();
        var classe = Guid.CreateVersion7();
        await Projeter(ecole, new EleveInscrit(eleve, Guid.CreateVersion7(), classe, Guid.CreateVersion7(), false, Maintenant));
        await Projeter(ecole, new EcheancierCree(Guid.CreateVersion7(), eleve, Guid.CreateVersion7(), 175_000, "XOF", 4, Maintenant));
        await Projeter(ecole, new PaiementRecu(Guid.CreateVersion7(), Guid.CreateVersion7(), eleve, 25_000, "XOF", "Especes", null, null, "C1-2026-000001", Maintenant));
        await Projeter(ecole, new PaiementRecu(Guid.CreateVersion7(), Guid.CreateVersion7(), eleve, 10_000, "XOF", "Especes", null, null, "C1-2026-000002", Maintenant));
        await Projeter(ecole, new EcheanceEnRetard(Guid.CreateVersion7(), Guid.CreateVersion7(), eleve, 150_000, "XOF", new DateOnly(2026, 10, 1), Maintenant));

        await using var scope = Scope(ecole);
        var store = scope.ServiceProvider.GetRequiredService<IProjectionStore>();
        var situation = (await store.ListerAsync<SituationFinanciereEleve>(new EcoleId(ecole), Ct)).ShouldHaveSingleItem();
        var jour = (await store.ListerAsync<EncaissementsParJour>(new EcoleId(ecole), Ct)).ShouldHaveSingleItem();

        situation.Classe.ShouldBe(classe);
        situation.ResteDu.ShouldBe(Money.FromXof(140_000));
        situation.EstEnImpaye.ShouldBeTrue();
        jour.Encaisse.ShouldBe(Money.FromXof(35_000));
        jour.Paiements.ShouldBe(2);
        (await store.ListerAsync<EffectifClasse>(new EcoleId(ecole), Ct)).ShouldHaveSingleItem().Effectif.ShouldBe(1);
    }

    [Fact]
    public async Task Le_fondateur_lit_les_ecoles_de_son_groupe_et_pas_les_autres()
    {
        var groupe = Guid.CreateVersion7();
        var principale = Guid.CreateVersion7();
        var soeur = Guid.CreateVersion7();
        var etrangere = Guid.CreateVersion7();
        await Projeter(principale, new EcoleCreee(principale, groupe, "Les Étoiles", "Trimestre", Maintenant));
        await Projeter(soeur, new EcoleCreee(soeur, groupe, "Les Lumières", "Trimestre", Maintenant));
        await Projeter(etrangere, new EcoleCreee(etrangere, null, "Autre", "Trimestre", Maintenant));
        await Projeter(soeur, new EleveInscrit(Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7(), false, Maintenant));

        await using var scope = Scope(principale);
        var store = scope.ServiceProvider.GetRequiredService<IProjectionStore>();
        var groupes = scope.ServiceProvider.GetRequiredService<IAnnuaireGroupes>();

        (await groupes.EcolesDuGroupeAsync(new EcoleId(principale), Ct)).Select(e => e.Value).ShouldBe([principale, soeur], ignoreOrder: true);
        (await store.ListerAsync<EffectifClasse>(new EcoleId(soeur), Ct)).ShouldHaveSingleItem();
        await Should.ThrowAsync<InvalidOperationException>(() => store.ListerAsync<EffectifClasse>(new EcoleId(etrangere), Ct));
    }

    [Fact]
    public async Task Une_reconstruction_suspend_la_consommation_et_n_efface_que_l_ecole_visee()
    {
        var (visee, autre) = (Guid.CreateVersion7(), Guid.CreateVersion7());
        foreach (var ecole in new[] { visee, autre })
        {
            await Projeter(ecole, new EleveInscrit(Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7(), false, Maintenant));
            await using var scope = Scope(ecole);
            var db = scope.ServiceProvider.GetRequiredService<ReportingDbContext>();
            db.Set<InboxMessage>().Add(new InboxMessage { EventId = Guid.CreateVersion7(), Topic = "t", EventType = "e", TenantId = ecole, ProcessedAt = DateTime.UtcNow });
            await db.SaveChangesAsync(Ct);
        }

        Guid id;
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            id = scope.ServiceProvider.GetRequiredService<IReconstructions>().Demander(new EcoleId(visee));
            scope.ServiceProvider.GetRequiredService<IReconstructions>().Demander(null);
            await scope.ServiceProvider.GetRequiredService<ReportingDbContext>().SaveChangesAsync(Ct);
        }

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var sql = scope.ServiceProvider.GetRequiredService<ReconstructionsSql>();
            (await sql.ReserverAsync(Ct)).ShouldBe(new ReconstructionReservee(id, visee));
            (await sql.EnCoursAsync(Ct)).ShouldBeTrue();
            (await sql.ReserverAsync(Ct)).ShouldBeNull();
        }

        await using (var scope = Scope(visee))
        {
            await scope.ServiceProvider.GetRequiredService<ReconstructionsSql>().EffacerAsync(visee, Ct);
        }

        (await Effectifs(visee)).ShouldBe(0);
        (await Effectifs(autre)).ShouldBe(1);
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ReportingDbContext>();
            (await db.Set<InboxMessage>().CountAsync(m => m.TenantId == visee, Ct)).ShouldBe(0);
            (await db.Set<InboxMessage>().CountAsync(m => m.TenantId == autre, Ct)).ShouldBe(1);

            var sql = scope.ServiceProvider.GetRequiredService<ReconstructionsSql>();
            await sql.TerminerAsync(id, new BilanRelecture(10, 4, 0, true), Ct);
            (await sql.EnCoursAsync(Ct)).ShouldBeFalse();
            var etat = await scope.ServiceProvider.GetRequiredService<IReconstructions>().ObtenirAsync(id, Ct);
            etat!.Statut.ShouldBe("Terminee");
            etat.Traites.ShouldBe(4);
        }
    }

    private async Task<int> Effectifs(Guid ecole)
    {
        await using var scope = Scope(ecole);
        return (await scope.ServiceProvider.GetRequiredService<IProjectionStore>().ListerAsync<EffectifClasse>(new EcoleId(ecole), Ct)).Count;
    }

    private async Task Projeter<T>(Guid ecole, T donnees)
        where T : notnull
    {
        await using var scope = Scope(ecole);
        var contexte = new IntegrationEventContext(Guid.NewGuid(), typeof(T).Name, 1, DateTime.UtcNow, ecole, "test", "test");
        await scope.ServiceProvider.GetRequiredService<IIntegrationEventHandler<T>>().HandleAsync(donnees, contexte, Ct);
        await scope.ServiceProvider.GetRequiredService<ReportingDbContext>().SaveChangesAsync(Ct);
    }

    private AsyncServiceScope Scope(Guid ecole)
    {
        var scope = factory.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<ITenantSetter>().SetTenant(ecole);
        return scope;
    }
}
