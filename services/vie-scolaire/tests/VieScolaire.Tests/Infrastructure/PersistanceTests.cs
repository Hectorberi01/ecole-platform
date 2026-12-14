using BuildingBlocks.Domain;
using BuildingBlocks.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using VieScolaire.Application.Abstractions;
using VieScolaire.Domain.CahierDeTextes;
using VieScolaire.Domain.Discipline;
using VieScolaire.Domain.EmploiDuTemps;
using VieScolaire.Domain.Presences;
using VieScolaire.Infrastructure.Persistence;
using VieScolaire.Tests.Api;
using Edt = VieScolaire.Domain.EmploiDuTemps.EmploiDuTemps;

namespace VieScolaire.Tests.Infrastructure;

/// <summary>Séances et appels, absences, emploi du temps, cahier de textes et lectures SQL sur SQL Server réel (Testcontainers).</summary>
public sealed class PersistanceTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly FakeTimeProvider _horloge = new(new DateTimeOffset(2026, 10, 5, 7, 0, 0, TimeSpan.Zero));

    private static readonly CreneauHoraire HuitHeures = CreneauHoraire.Depuis(new TimeOnly(8, 0), new TimeOnly(9, 0)).Value;

    [Fact]
    public async Task Un_appel_donne_ses_presences_et_les_absents_du_jour()
    {
        var ecole = new EcoleId(Guid.CreateVersion7());
        var classe = Guid.CreateVersion7();
        var enseignant = Guid.CreateVersion7();
        var absent = Guid.CreateVersion7();
        var seance = Seance.Planifier(ecole, classe, new DateOnly(2026, 10, 5), HuitHeures, "Mathématiques", enseignant);
        seance.FaireAppel(enseignant, [(absent, EtatPresence.Absent, null), (Guid.CreateVersion7(), EtatPresence.Retard, 10)], _horloge).IsSuccess.ShouldBeTrue();
        seance.ValiderAppel(_horloge).IsSuccess.ShouldBeTrue();
        var absences = Absence.DepuisAppel(seance, _horloge);
        await EnregistrerAsync(ecole, s =>
        {
            s.GetRequiredService<ISeanceRepository>().Add(seance);
            foreach (var absence in absences)
            {
                s.GetRequiredService<IAbsenceRepository>().Add(absence);
            }
        });

        await using var scope = Scope(ecole);
        var relue = await scope.ServiceProvider.GetRequiredService<ISeanceRepository>().GetAsync(seance.Id, Ct);
        var absents = await scope.ServiceProvider.GetRequiredService<ILecteurVieScolaire>().AbsentsAsync(new DateOnly(2026, 10, 5), Ct);

        relue!.Appel!.Presences.Count.ShouldBe(2);
        relue.Appel.Presences.Single(p => p.Etat == EtatPresence.Retard).Retard!.Valeur.ShouldBe(10);
        (await scope.ServiceProvider.GetRequiredService<ISeanceRepository>().ExisteAsync(classe, new DateOnly(2026, 10, 5), new TimeOnly(8, 0), Ct)).ShouldBeTrue();
        (await scope.ServiceProvider.GetRequiredService<IAbsenceRepository>().DeLaSeanceAsync(seance.Id, absent, Ct)).ShouldNotBeNull();
        absents.ShouldHaveSingleItem().Matiere.ShouldBe("MATHÉMATIQUES");

        var lecteur = scope.ServiceProvider.GetRequiredService<ILecteurVieScolaire>();
        var seanceLue = (await lecteur.SeancesAsync(new DateOnly(2026, 10, 5), new DateOnly(2026, 10, 5), classe, Ct)).ShouldHaveSingleItem();
        seanceLue.AppelValide.ShouldBeTrue();
        seanceLue.Debut.ShouldBe(new TimeOnly(8, 0));
        (await lecteur.SeancesAsync(new DateOnly(2026, 10, 6), new DateOnly(2026, 10, 9), classe, Ct)).ShouldBeEmpty();
        var absence = (await lecteur.AbsencesAsync(new DateOnly(2026, 10, 1), null, Ct)).ShouldHaveSingleItem();
        (await lecteur.AbsencesAsync(null, absence.EleveId, Ct)).ShouldHaveSingleItem();
        (await lecteur.AbsencesAsync(null, Guid.CreateVersion7(), Ct)).ShouldBeEmpty();
        absence.EleveId.ShouldBe(absent);
        absence.Debut.ShouldBe(new TimeOnly(8, 0));
    }

    [Fact]
    public async Task Une_absence_est_unique_par_seance_et_par_eleve()
    {
        var ecole = new EcoleId(Guid.CreateVersion7());
        var enseignant = Guid.CreateVersion7();
        var seance = Seance.Planifier(ecole, Guid.CreateVersion7(), new DateOnly(2026, 10, 6), HuitHeures, "Français", enseignant);
        seance.FaireAppel(enseignant, [(Guid.CreateVersion7(), EtatPresence.Absent, null)], _horloge).IsSuccess.ShouldBeTrue();
        seance.ValiderAppel(_horloge).IsSuccess.ShouldBeTrue();
        await EnregistrerAsync(ecole, s => s.GetRequiredService<IAbsenceRepository>().Add(Absence.DepuisAppel(seance, _horloge).Single()));

        await Should.ThrowAsync<DbUpdateException>(() =>
            EnregistrerAsync(ecole, s => s.GetRequiredService<IAbsenceRepository>().Add(Absence.DepuisAppel(seance, _horloge).Single())));
    }

    [Fact]
    public async Task L_emploi_du_temps_se_lit_avec_sa_version()
    {
        var ecole = new EcoleId(Guid.CreateVersion7());
        var classe = Guid.CreateVersion7();
        var edt = Edt.Creer(ecole, classe, Guid.CreateVersion7());
        edt.AjouterCreneau(JourSemaine.Mardi, HuitHeures, "Anglais", Guid.CreateVersion7(), Salle.Depuis("B12").Value).IsSuccess.ShouldBeTrue();
        edt.AjouterCreneau(JourSemaine.Lundi, HuitHeures, "Histoire", Guid.CreateVersion7(), null).IsSuccess.ShouldBeTrue();
        await EnregistrerAsync(ecole, s => s.GetRequiredService<IEmploiDuTempsRepository>().Add(edt));

        await using var scope = Scope(ecole);
        var dto = await scope.ServiceProvider.GetRequiredService<ILecteurVieScolaire>().EmploiDuTempsAsync(classe, Ct);
        var relu = await scope.ServiceProvider.GetRequiredService<IEmploiDuTempsRepository>().DeLaClasseAsync(classe, edt.AnneeScolaire, Ct);

        dto!.Creneaux.Select(c => c.Jour).ShouldBe(["Lundi", "Mardi"]);
        dto.Version.ShouldBeGreaterThan(0u);
        relu!.Creneaux.Count.ShouldBe(2);

        var creneaux = await scope.ServiceProvider.GetRequiredService<ILecteurVieScolaire>().CreneauxAsync(Ct);
        creneaux.Select(c => c.Jour).ShouldBe(["Lundi", "Mardi"]);
        creneaux.ShouldAllBe(c => c.ClasseId == classe && !c.Publie);
    }

    [Fact]
    public async Task Les_devoirs_et_incidents_sont_relus()
    {
        var ecole = new EcoleId(Guid.CreateVersion7());
        var classe = Guid.CreateVersion7();
        var enseignant = Guid.CreateVersion7();
        var entree = EntreeCahierDeTextes.Remplir(ecole, classe, "SVT", new DateOnly(2026, 10, 5), null, enseignant, "La cellule").Value;
        entree.DonnerDevoir(enseignant, "Schéma de la cellule", new DateOnly(2026, 10, 12), _horloge).IsSuccess.ShouldBeTrue();
        var eleves = new[] { Guid.CreateVersion7(), Guid.CreateVersion7() };
        var incident = Incident.Signaler(ecole, new DateOnly(2026, 10, 5), "Bagarre dans la cour", Gravite.Depuis(2).Value, eleves, Guid.CreateVersion7(), _horloge).Value;
        var sanction = Sanction.Proposer(ecole, eleves[0], incident, TypeSanction.Retenue, DureeSanction.Depuis(2).Value, new DateOnly(2026, 10, 7), Guid.CreateVersion7()).Value;
        await EnregistrerAsync(ecole, s =>
        {
            s.GetRequiredService<ICahierDeTextesRepository>().Add(entree);
            s.GetRequiredService<IIncidentRepository>().Add(incident);
            s.GetRequiredService<ISanctionRepository>().Add(sanction);
        });

        await using var scope = Scope(ecole);
        var devoirs = await scope.ServiceProvider.GetRequiredService<ILecteurVieScolaire>().DevoirsAsync(classe, new DateOnly(2026, 10, 6), Ct);
        var relu = await scope.ServiceProvider.GetRequiredService<IIncidentRepository>().GetAsync(incident.Id, Ct);

        devoirs.ShouldHaveSingleItem().Consigne.ShouldBe("Schéma de la cellule");
        var cahier = (await scope.ServiceProvider.GetRequiredService<ILecteurVieScolaire>().CahierAsync(new DateOnly(2026, 10, 1), new DateOnly(2026, 10, 9), Ct)).ShouldHaveSingleItem();
        (cahier.Contenu, cahier.Consigne, cahier.Remise).ShouldBe(("La cellule", "Schéma de la cellule", (DateOnly?)new DateOnly(2026, 10, 12)));
        relu!.Eleves.ShouldBe(eleves, ignoreOrder: true);

        var lecteur = scope.ServiceProvider.GetRequiredService<ILecteurVieScolaire>();
        (await lecteur.IncidentsAsync(Ct)).ShouldHaveSingleItem().Eleves.ShouldBe(eleves, ignoreOrder: true);
        var sanctionLue = (await lecteur.SanctionsAsync(Ct)).ShouldHaveSingleItem();
        sanctionLue.Type.ShouldBe("Retenue");
        sanctionLue.IncidentId.ShouldBe(incident.Id.Value);
        sanctionLue.Statut.ShouldBe("Proposee");
    }

    [Fact]
    public async Task Les_copies_locales_suivent_les_eleves_et_les_enseignants()
    {
        var ecole = new EcoleId(Guid.CreateVersion7());
        var eleve = Guid.CreateVersion7();
        var classe = Guid.CreateVersion7();
        var compte = Guid.CreateVersion7();
        var employe = Guid.CreateVersion7();
        await using (var scope = Scope(ecole))
        {
            var referentiel = scope.ServiceProvider.GetRequiredService<IAlimentationReferentiel>();
            await referentiel.InscrireAsync(Guid.CreateVersion7(), eleve, Ct);
            await referentiel.AffecterAsync(Guid.CreateVersion7(), employe, compte, classe, "SVT", Ct);
            await scope.ServiceProvider.GetRequiredService<VieScolaireDbContext>().SaveChangesAsync(Ct);
        }

        await using (var scope = Scope(ecole))
        {
            await scope.ServiceProvider.GetRequiredService<IAlimentationReferentiel>().InscrireAsync(classe, eleve, Ct);
            await scope.ServiceProvider.GetRequiredService<VieScolaireDbContext>().SaveChangesAsync(Ct);
        }

        await using var lecture = Scope(ecole);
        var local = lecture.ServiceProvider.GetRequiredService<IReferentielLocal>();
        (await local.ClasseDeLEleveAsync(eleve, Ct)).ShouldBe(classe);
        (await local.EmployeDuCompteAsync(compte, Ct)).ShouldBe(employe);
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
        await scope.ServiceProvider.GetRequiredService<VieScolaireDbContext>().SaveChangesAsync(Ct);
    }
}
