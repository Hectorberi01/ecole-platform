using BuildingBlocks.Domain;
using BuildingBlocks.Persistence.Lecture;
using BuildingBlocks.Tenancy;
using Evaluation.Application.Abstractions;
using Evaluation.Domain.Bulletins;
using Evaluation.Domain.Calcul;
using Evaluation.Domain.Notes;
using Evaluation.Domain.Programme;
using Evaluation.Infrastructure.Persistence;
using Evaluation.Tests.Api;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using EvaluationNotee = Evaluation.Domain.Notes.Evaluation;

namespace Evaluation.Tests.Infrastructure;

/// <summary>Notes et historique, bulletins, copies locales et lectures SQL sur SQL Server réel (Testcontainers).</summary>
public sealed class PersistanceTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private readonly FakeTimeProvider _horloge = new(new DateTimeOffset(2026, 11, 10, 8, 0, 0, TimeSpan.Zero));

    [Fact]
    public async Task Une_correction_de_note_ajoute_une_ligne_d_historique()
    {
        var ecole = new EcoleId(Guid.CreateVersion7());
        var classe = Guid.CreateVersion7();
        var periode = Guid.CreateVersion7();
        var eleve = Guid.CreateVersion7();
        var enseignant = Guid.CreateVersion7();
        var evaluation = Planifier(ecole, classe, periode, enseignant);
        evaluation.SaisirNotes(enseignant, [(eleve, 12m)], _horloge).IsSuccess.ShouldBeTrue();
        await EnregistrerAsync(ecole, s =>
        {
            s.GetRequiredService<IEvaluationRepository>().Add(evaluation);
            s.GetRequiredService<IAlimentationReferentiel>().InscrireAsync(classe, eleve, Ct).GetAwaiter().GetResult();
        });

        await using (var scope = Scope(ecole))
        {
            var relue = await scope.ServiceProvider.GetRequiredService<IEvaluationRepository>().GetAsync(evaluation.Id, Ct);
            relue!.SaisirNotes(enseignant, [(eleve, 14.5m)], _horloge).IsSuccess.ShouldBeTrue();
            relue.Publier(_horloge).IsSuccess.ShouldBeTrue();
            await scope.ServiceProvider.GetRequiredService<EvaluationDbContext>().SaveChangesAsync(Ct);
        }

        await using var lecture = Scope(ecole);
        var historique = await lecture.ServiceProvider.GetRequiredService<EvaluationDbContext>()
            .ListeAsync<decimal?>("SELECT ancienne FROM notes_historique WHERE evaluation_id = @id UNION ALL SELECT nouvelle FROM notes_historique WHERE evaluation_id = @id", new { id = evaluation.Id.Value }, Ct);
        var lecteur = lecture.ServiceProvider.GetRequiredService<ILecteurEvaluation>();
        var notes = await lecteur.NotesPublieesAsync(eleve, periode, Ct);
        var suivi = await lecteur.SuiviAsync(classe, periode, Ct);

        historique.ShouldBe([12m, 14.5m]); // une correction : une ligne (ancienne, nouvelle)
        notes.ShouldHaveSingleItem().Valeur.ShouldBe(14.5m);
        var matiere = suivi.ShouldHaveSingleItem();
        matiere.NotesSaisies.ShouldBe(1);
        matiere.NotesAttendues.ShouldBe(1);

        var lue = (await lecteur.EvaluationsAsync(periode, classe, Ct)).ShouldHaveSingleItem();
        lue.Type.ShouldBe("Devoir");
        lue.Publiee.ShouldBeTrue();
        lue.Notes.ShouldHaveSingleItem().Valeur.ShouldBe(14.5m);
        (await lecteur.EvaluationsAsync(Guid.CreateVersion7(), null, Ct)).ShouldBeEmpty();
    }

    [Fact]
    public async Task Un_plan_et_un_bulletin_sont_relus_avec_rangs_et_lignes()
    {
        var ecole = new EcoleId(Guid.CreateVersion7());
        var annee = Guid.CreateVersion7();
        var plan = PlanEvaluation.Creer(ecole, annee, "Sixieme", null).Value;
        plan.AjouterMatiere(CodeMatiere.Depuis("MATH").Value, "Mathématiques", Coefficient.Depuis(4).Value, _horloge).IsSuccess.ShouldBeTrue();
        var bulletin = Bulletin(ecole, Guid.CreateVersion7(), Guid.CreateVersion7());
        await EnregistrerAsync(ecole, s =>
        {
            s.GetRequiredService<IPlanEvaluationRepository>().Add(plan);
            s.GetRequiredService<IBulletinRepository>().Add(bulletin);
        });

        await using var scope = Scope(ecole);
        var planRelu = await scope.ServiceProvider.GetRequiredService<IPlanEvaluationRepository>().PourAsync(annee, "Sixieme", null, Ct);
        var bulletinRelu = await scope.ServiceProvider.GetRequiredService<IBulletinRepository>().DeLEleveAsync(bulletin.Eleve, bulletin.Periode, Ct);

        planRelu!.Matieres.ShouldHaveSingleItem().Coefficient.Valeur.ShouldBe(4);
        planRelu.Poids.ShouldBe(PoidsTypesEvaluation.ParDefaut);
        bulletinRelu!.Rang.ShouldBe(new Rang(2, 30, false));
        bulletinRelu.Lignes.ShouldHaveSingleItem().Moyenne.ShouldBe(Moyenne.FromValue(13.25m));

        var lecteur = scope.ServiceProvider.GetRequiredService<ILecteurEvaluation>();
        var planLu = (await lecteur.PlansAsync(annee, Ct)).ShouldHaveSingleItem();
        planLu.Niveau.ShouldBe("Sixieme");
        planLu.Matieres.ShouldHaveSingleItem().Coefficient.ShouldBe(4);
        var etat = (await lecteur.EtatBulletinsAsync(bulletin.Periode, Ct)).ShouldHaveSingleItem();
        etat.Statut.ShouldBe("Brouillon");
        etat.Nombre.ShouldBe(1);
        (await lecteur.ConseilsAsync(bulletin.Periode, Ct)).ShouldBeEmpty();
    }

    [Fact]
    public async Task L_ecole_d_accueil_lit_les_bulletins_publies_de_l_eleve_transfere()
    {
        var origine = new EcoleId(Guid.CreateVersion7());
        var eleve = Guid.CreateVersion7();
        var publie = Bulletin(origine, eleve, Guid.CreateVersion7());
        publie.Valider(Guid.CreateVersion7(), _horloge).IsSuccess.ShouldBeTrue();
        publie.Publier("bulletins/b.pdf", _horloge).IsSuccess.ShouldBeTrue();
        var brouillon = Bulletin(origine, eleve, Guid.CreateVersion7());
        await EnregistrerAsync(origine, s =>
        {
            s.GetRequiredService<IBulletinRepository>().Add(publie);
            s.GetRequiredService<IBulletinRepository>().Add(brouillon);
        });

        await using var accueil = Scope(new EcoleId(Guid.CreateVersion7()));
        var bulletins = await accueil.ServiceProvider.GetRequiredService<IBulletinRepository>().PubliesDeAsync(origine, eleve, Ct);

        bulletins.ShouldHaveSingleItem().Id.ShouldBe(publie.Id);
        bulletins[0].Lignes.ShouldHaveSingleItem();
    }

    [Fact]
    public async Task Les_copies_locales_donnent_classes_eleves_affectations_et_departs()
    {
        var ecole = new EcoleId(Guid.CreateVersion7());
        var classe = Guid.CreateVersion7();
        var enseignant = Guid.CreateVersion7();
        var demande = Guid.CreateVersion7();
        await using (var scope = Scope(ecole))
        {
            var referentiel = scope.ServiceProvider.GetRequiredService<IAlimentationReferentiel>();
            await referentiel.EnregistrerClasseAsync(classe, Guid.CreateVersion7(), "Sixieme", null, Ct);
            await referentiel.InscrireAsync(classe, Guid.CreateVersion7(), Ct);
            await referentiel.AffecterAsync(Guid.CreateVersion7(), enseignant, classe, "MATH", Ct);
            await referentiel.EnregistrerDepartAsync(demande, ecole.Value, Guid.CreateVersion7(), Ct);
            await scope.ServiceProvider.GetRequiredService<EvaluationDbContext>().SaveChangesAsync(Ct);
        }

        await using var lecture = Scope(ecole);
        var local = lecture.ServiceProvider.GetRequiredService<IReferentielLocal>();
        (await local.ClasseAsync(classe, Ct))!.Niveau.ShouldBe("Sixieme");
        (await local.ElevesAsync(classe, Ct)).ShouldHaveSingleItem();
        (await local.EstAffecteAsync(enseignant, classe, "MATH", Ct)).ShouldBeTrue();

        await using var autre = Scope(new EcoleId(Guid.CreateVersion7()));
        (await autre.ServiceProvider.GetRequiredService<IReferentielLocal>().OrigineDuTransfertAsync(demande, Ct))!.Value.Ecole.ShouldBe(ecole.Value);
    }

    private static EvaluationNotee Planifier(EcoleId ecole, Guid classe, Guid periode, Guid enseignant) =>
        EvaluationNotee.Planifier(ecole, classe, CodeMatiere.Depuis("MATH").Value, periode, TypeEvaluation.Devoir, new DateOnly(2026, 11, 5), Bareme.Sur20, enseignant, true).Value;

    private static Bulletin Bulletin(EcoleId ecole, Guid eleve, Guid periode)
    {
        var ligne = new LigneCalculee(CodeMatiere.Depuis("MATH").Value, "Mathématiques", Coefficient.Depuis(4).Value, Moyenne.FromValue(13.25m), new Rang(3, 30, false));
        return Evaluation.Domain.Bulletins.Bulletin.Generer(ecole, eleve, Guid.CreateVersion7(), periode, [ligne], Moyenne.FromValue(13.25m), new Rang(2, 30, false)).Value;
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
        await scope.ServiceProvider.GetRequiredService<EvaluationDbContext>().SaveChangesAsync(Ct);
    }
}
