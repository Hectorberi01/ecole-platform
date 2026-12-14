using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Behaviors;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using V1 = VieScolaire.Contracts.V1;
using VieScolaire.Application.Discipline.Commands.ProposerSanction;
using VieScolaire.Application.Discipline.Commands.ValiderSanction;
using VieScolaire.Application.Echanges;
using VieScolaire.Application.EmploiDuTemps.Commands.AnnulerSeance;
using VieScolaire.Application.EmploiDuTemps.Commands.DefinirEmploiDuTemps;
using VieScolaire.Application.EmploiDuTemps.Commands.GenererSeances;
using VieScolaire.Application.EmploiDuTemps.Commands.PublierEmploiDuTemps;
using VieScolaire.Application.Presences.Commands.DeciderJustificatif;
using VieScolaire.Application.Presences.Commands.JustifierAbsence;
using VieScolaire.Application.Presences.Commands.SignalerRetard;
using VieScolaire.Application.Presences.Commands.ValiderAppel;
using VieScolaire.Domain.Discipline;
using VieScolaire.Domain.EmploiDuTemps;
using VieScolaire.Domain.Presences;
using VieScolaire.Tests.Application.Fakes;
using static VieScolaire.Tests.Application.Fakes.VieScolaireDeTest;

namespace VieScolaire.Tests.Application;

public sealed class JourneeTests : IDisposable
{
    private static readonly Guid Classe = Guid.CreateVersion7();
    private static readonly Guid Afi = Guid.CreateVersion7();
    private static readonly Guid Kossi = Guid.CreateVersion7();

    private readonly ApplicationDeTest _app = Creer();
    private readonly Guid _professeur = Guid.CreateVersion7();
    private readonly Guid _employe = Guid.CreateVersion7();

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task De_l_emploi_du_temps_a_l_appel_puis_au_justificatif_accepte()
    {
        await Recevoir(new Rh.Contracts.V1.EnseignantAffecte(Guid.CreateVersion7(), _employe, _professeur, Classe, "MATHS", Guid.CreateVersion7(), Maintenant));
        _app.Utilisateur.Devient(Ecole, Roles.Censeur);
        var creneau = new CreneauSaisi(JourSemaineDto.Lundi, new TimeOnly(8, 0), new TimeOnly(10, 0), "MATHS", _professeur, "Salle 3");
        var annee = Guid.CreateVersion7();
        (await _app.Envoyer(new DefinirEmploiDuTempsCommand(Classe, annee, [creneau]))).IsSuccess.ShouldBeTrue();
        (await _app.Envoyer(new PublierEmploiDuTempsCommand(Classe, annee))).IsSuccess.ShouldBeTrue();

        // La publication a déjà planifié la semaine en cours : la tâche du dimanche n'ajoute rien, puis prépare la suivante.
        (await _app.Envoyer(new GenererSeancesCommand(new DateOnly(2026, 10, 7)))).Value.ShouldBe(0);
        (await _app.Envoyer(new GenererSeancesCommand(new DateOnly(2026, 10, 12)))).Value.ShouldBe(1);
        var seance = _app.Service<SeancesEnMemoire>().Tous.Single(s => s.Date == new DateOnly(2026, 10, 5));

        _app.Utilisateur.Devient(Ecole, Roles.Enseignant);
        _app.Utilisateur.Id = _professeur;
        var appel = new ValiderAppelCommand(Guid.CreateVersion7(), Maintenant, seance.Id.Value, [new PresenceSaisie(Afi, EtatPresenceDto.Absent), new PresenceSaisie(Kossi, EtatPresenceDto.Present)]);
        (await _app.Envoyer(appel)).IsSuccess.ShouldBeTrue();
        (await _app.Envoyer(appel)).IsSuccess.ShouldBeTrue();

        var absence = _app.Publicateur.De<V1.AbsenceSignalee>().ShouldHaveSingleItem();
        absence.EleveId.ShouldBe(Afi);
        var faite = _app.Publicateur.De<V1.SeanceEffectuee>().ShouldHaveSingleItem();
        (faite.EnseignantId, faite.DureeMinutes).ShouldBe((_employe, 120));

        _app.Utilisateur.Devient(Ecole, Roles.Parent);
        (await _app.Envoyer(new JustifierAbsenceCommand(absence.AbsenceId, "Panne de réveil"))).IsSuccess.ShouldBeTrue();
        _app.Utilisateur.Devient(Ecole, Roles.Surveillant);
        (await _app.Envoyer(new DeciderJustificatifCommand(absence.AbsenceId, false, "Motif non recevable"))).IsSuccess.ShouldBeTrue();
        _app.Utilisateur.Devient(Ecole, Roles.Parent);
        using var certificat = new MemoryStream([1, 2, 3]);
        (await _app.Envoyer(new JustifierAbsenceCommand(absence.AbsenceId, "Consultation médicale", certificat, "certificat.pdf"))).IsSuccess.ShouldBeTrue();
        _app.Service<StockageEnMemoire>().Fichiers.Keys.ShouldHaveSingleItem().ShouldEndWith("/certificat.pdf");
        _app.Utilisateur.Devient(Ecole, Roles.Surveillant);
        (await _app.Envoyer(new DeciderJustificatifCommand(absence.AbsenceId, true))).IsSuccess.ShouldBeTrue();

        var justifiee = _app.Publicateur.De<V1.AbsenceJustifiee>().ShouldHaveSingleItem();
        (justifiee.ClasseId, justifiee.Date).ShouldBe((Classe, new DateOnly(2026, 10, 5)));
        _app.Service<AbsencesEnMemoire>().Tous.Single().Statut.ShouldBe(StatutAbsence.Justifiee);
    }

    [Fact]
    public async Task Une_seance_annulee_n_accepte_plus_d_appel()
    {
        var seance = Seance.Planifier(new BuildingBlocks.Domain.EcoleId(Ecole), Classe, new DateOnly(2026, 10, 5), CreneauHoraire.Depuis(new TimeOnly(8, 0), new TimeOnly(10, 0)).Value, "MATHS", _professeur);
        _app.Service<SeancesEnMemoire>().Add(seance);
        _app.Utilisateur.Devient(Ecole, Roles.Censeur);

        (await _app.Envoyer(new AnnulerSeanceCommand(seance.Id.Value, " "))).IsFailure.ShouldBeTrue();
        (await _app.Envoyer(new AnnulerSeanceCommand(seance.Id.Value, "Professeur en formation"))).IsSuccess.ShouldBeTrue();

        _app.Utilisateur.Devient(Ecole, Roles.Enseignant);
        (await _app.Envoyer(new ValiderAppelCommand(Guid.CreateVersion7(), Maintenant, seance.Id.Value, [new PresenceSaisie(Afi, EtatPresenceDto.Present)]))).Error.ShouldBe(PresencesErrors.SeanceAnnulee);
    }

    [Fact]
    public async Task Un_absent_signale_en_retard_apres_l_appel_n_est_plus_absent()
    {
        var seance = Seance.Planifier(new BuildingBlocks.Domain.EcoleId(Ecole), Classe, new DateOnly(2026, 10, 5), CreneauHoraire.Depuis(new TimeOnly(8, 0), new TimeOnly(10, 0)).Value, "MATHS", _professeur);
        _app.Service<SeancesEnMemoire>().Add(seance);
        _app.Utilisateur.Devient(Ecole, Roles.Enseignant);
        (await _app.Envoyer(new ValiderAppelCommand(Guid.CreateVersion7(), Maintenant, seance.Id.Value, [new PresenceSaisie(Afi, EtatPresenceDto.Absent), new PresenceSaisie(Kossi, EtatPresenceDto.Present)]))).IsSuccess.ShouldBeTrue();

        _app.Utilisateur.Devient(Ecole, Roles.Surveillant);
        (await _app.Envoyer(new SignalerRetardCommand(seance.Id.Value, Afi, 25))).IsSuccess.ShouldBeTrue();
        (await _app.Envoyer(new SignalerRetardCommand(seance.Id.Value, Kossi, 5))).Error.ShouldBe(PresencesErrors.RetardSurPresent);

        _app.Service<AbsencesEnMemoire>().Tous.Single().Statut.ShouldBe(StatutAbsence.ConvertieEnRetard);
        _app.Publicateur.De<V1.RetardSignale>().ShouldHaveSingleItem().EleveId.ShouldBe(Afi);
    }

    [Fact]
    public async Task Un_appel_avec_un_eleve_en_double_ou_un_justificatif_html_est_refuse_avant_le_domaine()
    {
        var seance = Seance.Planifier(new BuildingBlocks.Domain.EcoleId(Ecole), Classe, new DateOnly(2026, 10, 5), CreneauHoraire.Depuis(new TimeOnly(8, 0), new TimeOnly(10, 0)).Value, "MATHS", _professeur);
        _app.Service<SeancesEnMemoire>().Add(seance);
        _app.Utilisateur.Devient(Ecole, Roles.Enseignant);

        var doublon = new ValiderAppelCommand(Guid.CreateVersion7(), Maintenant, seance.Id.Value, [new PresenceSaisie(Afi, EtatPresenceDto.Absent), new PresenceSaisie(Afi, EtatPresenceDto.Present)]);
        (await Should.ThrowAsync<RequestValidationException>(() => _app.Envoyer(doublon))).Errors.ShouldContainKey("Presences");

        _app.Utilisateur.Devient(Ecole, Roles.Parent);
        using var page = new MemoryStream([1, 2, 3]);
        await Should.ThrowAsync<RequestValidationException>(() => _app.Envoyer(new JustifierAbsenceCommand(Guid.CreateVersion7(), "Malade", page, "mot.html")));
        _app.Service<StockageEnMemoire>().Fichiers.ShouldBeEmpty();
    }

    [Fact]
    public async Task Une_sanction_proposee_n_est_annoncee_aux_parents_qu_une_fois_validee()
    {
        _app.Utilisateur.Devient(Ecole, Roles.Censeur);
        var sanction = (await _app.Envoyer(new ProposerSanctionCommand(Kossi, TypeSanctionDto.Retenue, new DateOnly(2026, 10, 7), Duree: 2))).Value;
        _app.Publicateur.De<V1.SanctionPrononcee>().ShouldBeEmpty();

        _app.Utilisateur.Devient(Ecole, Roles.Directeur);
        (await _app.Envoyer(new ValiderSanctionCommand(sanction))).IsSuccess.ShouldBeTrue();

        _app.Publicateur.De<V1.SanctionPrononcee>().ShouldHaveSingleItem().Type.ShouldBe("Retenue");
        _app.Service<SanctionsEnMemoire>().Tous.Single().Statut.ShouldBe(StatutSanction.Prononcee);
    }

    [Fact]
    public async Task Un_eleve_reinscrit_rejoint_la_liste_d_appel_de_sa_nouvelle_classe()
    {
        var nouvelle = Guid.CreateVersion7();
        await Recevoir(new Scolarite.Contracts.V1.EleveInscrit(Afi, Guid.CreateVersion7(), Classe, Guid.CreateVersion7(), false, Maintenant));

        await Recevoir(new Scolarite.Contracts.V1.EleveReinscrit(Afi, Guid.CreateVersion7(), nouvelle, Guid.CreateVersion7(), Maintenant));

        (await _app.Service<ReferentielEnMemoire>().ClasseDeLEleveAsync(Afi, CancellationToken.None)).ShouldBe(nouvelle);
    }

    private async Task Recevoir<T>(T evenement)
    {
        _app.Utilisateur.DevientSysteme(Ecole);
        var contexte = new IntegrationEventContext(Guid.CreateVersion7(), typeof(T).Name, 1, DateTime.UtcNow, Ecole, "test", "correlation");
        await _app.Service<IIntegrationEventHandler<T>>().HandleAsync(evenement, contexte, CancellationToken.None);
        await _app.Service<IUnitOfWork>().SaveChangesAsync(CancellationToken.None);
    }
}
