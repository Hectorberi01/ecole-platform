using BuildingBlocks.Domain;
using BuildingBlocks.Persistence.Lecture;
using BuildingBlocks.Tenancy;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using Rh.Application.Abstractions;
using Rh.Domain.Affectations;
using Rh.Domain.Contrats;
using Rh.Domain.Paie;
using Rh.Domain.Personnel;
using Rh.Domain.Temps;
using Rh.Infrastructure.Persistence;
using Rh.Tests.Api;

namespace Rh.Tests.Infrastructure;

/// <summary>Dépôts, chiffrement des montants et lectures SQL sur SQL Server réel (Testcontainers).</summary>
public sealed class PersistanceTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly FakeTimeProvider _horloge = new(new DateTimeOffset(2026, 10, 1, 8, 0, 0, TimeSpan.Zero));

    [Fact]
    public async Task Le_salaire_est_chiffre_en_base_et_relu_en_clair()
    {
        var ecole = new EcoleId(Guid.CreateVersion7());
        var employe = Employe.Embaucher(ecole, "Dossou", "Rémi", null, TypePoste.Enseignant, new DateOnly(2026, 9, 1), _horloge).Value;
        var contrat = Contrat.Signer(employe, TypeContrat.Titulaire, PeriodeContrat.Depuis(new DateOnly(2026, 9, 1), null).Value,
            SalaireMensuel.Depuis(Money.FromXof(180_000)).Value, null, false, _horloge).Value;
        await EnregistrerAsync(ecole, s =>
        {
            s.GetRequiredService<IEmployeRepository>().Add(employe);
            s.GetRequiredService<IContratRepository>().Add(contrat);
        });

        await using var scope = Scope(ecole);
        var relu = await scope.ServiceProvider.GetRequiredService<IContratRepository>().EnCoursAsync(employe.Id, Ct);
        var brut = await scope.ServiceProvider.GetRequiredService<RhDbContext>().PremierAsync<string>("SELECT salaire FROM contrats WHERE id = @id", new { id = contrat.Id.Value }, Ct);
        var personnel = await scope.ServiceProvider.GetRequiredService<ILecteurRh>().PersonnelAsync(true, Ct);

        relu!.Salaire!.Montant.ShouldBe(Money.FromXof(180_000));
        brut.ShouldNotBeNull().ShouldNotContain("180000");
        var ligne = personnel.ShouldHaveSingleItem();
        ligne.Postes.ShouldBe(["Enseignant"]);
        ligne.Contrat.ShouldBe("Titulaire");

        var dossier = (await scope.ServiceProvider.GetRequiredService<ILecteurRh>().DossiersAsync(Ct)).ShouldHaveSingleItem();
        dossier.Postes.ShouldBe(["Enseignant"]);
        var contratLu = dossier.Contrats.ShouldHaveSingleItem();
        contratLu.SalaireMensuel.ShouldBe(180_000);
        contratLu.EnCours.ShouldBeTrue();
    }

    [Fact]
    public async Task Les_affectations_retirees_ne_sont_plus_listees()
    {
        var ecole = new EcoleId(Guid.CreateVersion7());
        var annee = Guid.CreateVersion7();
        var enseignant = Employe.Embaucher(ecole, "Hounkpè", "Luc", null, TypePoste.Enseignant, new DateOnly(2026, 9, 1), _horloge).Value;
        var maths = Affectation.Affecter(enseignant, Guid.CreateVersion7(), "MATH", annee, [], _horloge).Value;
        var francais = Affectation.Affecter(enseignant, Guid.CreateVersion7(), "FRA", annee, [], _horloge).Value;
        francais.Retirer(_horloge).IsSuccess.ShouldBeTrue();
        await EnregistrerAsync(ecole, s =>
        {
            s.GetRequiredService<IEmployeRepository>().Add(enseignant);
            s.GetRequiredService<IAffectationRepository>().Add(maths);
            s.GetRequiredService<IAffectationRepository>().Add(francais);
        });

        await using var scope = Scope(ecole);
        var lecteur = scope.ServiceProvider.GetRequiredService<ILecteurRh>();

        var affectation = (await lecteur.AffectationsAsync(annee, Ct)).ShouldHaveSingleItem();
        affectation.Matiere.ShouldBe("MATH");
        affectation.EmployeId.ShouldBe(enseignant.Id.Value);
        (await lecteur.AffectationsAsync(Guid.CreateVersion7(), Ct)).ShouldBeEmpty();
    }

    [Fact]
    public async Task Une_periode_de_paie_garde_bulletins_primes_et_avances()
    {
        var ecole = new EcoleId(Guid.CreateVersion7());
        var employe = EmployeId.Nouveau();
        var mois = MoisPaie.Depuis(2026, 10).Value;
        var periode = PeriodeDePaie.Ouvrir(ecole, mois, PlafondAvance.ParDefaut);
        periode.AjouterBulletin(employe, Money.FromXof(150_000)).IsSuccess.ShouldBeTrue();
        periode.AjouterPrime(employe, "Prime de rendement", Money.FromXof(20_000)).IsSuccess.ShouldBeTrue();
        periode.AjouterRetenue(employe, "CNSS", Money.FromXof(5_000)).IsSuccess.ShouldBeTrue();
        periode.AccorderAvance(employe, Money.FromXof(30_000), new DateOnly(2026, 10, 15)).IsSuccess.ShouldBeTrue();
        await EnregistrerAsync(ecole, s => s.GetRequiredService<IPeriodeDePaieRepository>().Add(periode));

        await using var scope = Scope(ecole);
        var relue = await scope.ServiceProvider.GetRequiredService<IPeriodeDePaieRepository>().PourAsync(mois, Ct);

        var bulletin = relue!.Bulletins.ShouldHaveSingleItem();
        bulletin.Brut.ShouldBe(Money.FromXof(170_000));
        bulletin.Net.ShouldBe(Money.FromXof(135_000));
        relue.Plafond.ShouldBe(PlafondAvance.ParDefaut);

        var lue = (await scope.ServiceProvider.GetRequiredService<ILecteurRh>().PeriodesPaieAsync(Ct)).ShouldHaveSingleItem();
        lue.Statut.ShouldBe("Brouillon");
        var bulletinLu = lue.Bulletins.ShouldHaveSingleItem();
        bulletinLu.SalaireBase.ShouldBe(150_000);
        bulletinLu.Avances.ShouldHaveSingleItem().Montant.ShouldBe(30_000);
        bulletinLu.Net.ShouldBe(135_000);
    }

    [Fact]
    public async Task Les_heures_du_mois_se_lisent_depuis_la_feuille()
    {
        var ecole = new EcoleId(Guid.CreateVersion7());
        var employe = EmployeId.Nouveau();
        var feuille = FeuilleDHeures.Ouvrir(ecole, employe, MoisPaie.Depuis(2026, 10).Value);
        feuille.AjouterSeance(Guid.CreateVersion7(), new DateOnly(2026, 10, 5), Guid.CreateVersion7(), HeuresEffectuees.Depuis(55).Value).IsSuccess.ShouldBeTrue();
        feuille.AjouterSeance(Guid.CreateVersion7(), new DateOnly(2026, 10, 6), Guid.CreateVersion7(), HeuresEffectuees.Depuis(110).Value).IsSuccess.ShouldBeTrue();
        await EnregistrerAsync(ecole, s => s.GetRequiredService<IFeuilleDHeuresRepository>().Add(feuille));

        await using var scope = Scope(ecole);
        var heures = await scope.ServiceProvider.GetRequiredService<ILecteurRh>().HeuresAsync(employe.Value, 2026, 10, Ct);
        var relue = await scope.ServiceProvider.GetRequiredService<IFeuilleDHeuresRepository>().PourAsync(employe, MoisPaie.Depuis(2026, 10).Value, Ct);

        heures!.TotalMinutes.ShouldBe(165);
        heures.Lignes.Count.ShouldBe(2);
        relue!.Lignes.Count.ShouldBe(2);

        var feuilleLue = (await scope.ServiceProvider.GetRequiredService<ILecteurRh>().FeuillesHeuresAsync(Ct)).ShouldHaveSingleItem();
        feuilleLue.Lignes.Sum(l => l.Minutes).ShouldBe(165);
    }

    [Fact]
    public async Task Les_conges_se_lisent_du_plus_recent_au_plus_ancien()
    {
        var ecole = new EcoleId(Guid.CreateVersion7());
        var employe = EmployeId.Nouveau();
        var ancien = Conge.Demander(ecole, employe, TypeConge.Maladie, new DateOnly(2026, 10, 2), new DateOnly(2026, 10, 3)).Value;
        var recent = Conge.Demander(ecole, employe, TypeConge.Annuel, new DateOnly(2026, 12, 20), new DateOnly(2026, 12, 24)).Value;
        await EnregistrerAsync(ecole, s =>
        {
            s.GetRequiredService<ICongeRepository>().Add(ancien);
            s.GetRequiredService<ICongeRepository>().Add(recent);
        });

        await using var scope = Scope(ecole);
        var conges = await scope.ServiceProvider.GetRequiredService<ILecteurRh>().CongesAsync(Ct);

        conges.Select(c => c.Type).ShouldBe(["Annuel", "Maladie"]);
        conges.ShouldAllBe(c => c.Statut == "Demande" && c.EmployeId == employe.Value);
    }

    private AsyncServiceScope Scope(EcoleId ecole)
    {
        var scope = factory.Services.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<ITenantSetter>().SetTenant(ecole.Value);
        return scope;
    }

    private async Task EnregistrerAsync(EcoleId ecole, Action<IServiceProvider> ajouter)
    {
        await using var scope = Scope(ecole);
        ajouter(scope.ServiceProvider);
        await scope.ServiceProvider.GetRequiredService<RhDbContext>().SaveChangesAsync(Ct);
    }
}
