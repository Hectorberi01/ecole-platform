using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using Rh.Application.Affectations.Commands.AffecterEnseignant;
using Rh.Application.Contrats.Commands.SignerContrat;
using Rh.Application.Echanges;
using Rh.Application.Paie.Commands.AccorderAvance;
using Rh.Application.Paie.Commands.AjouterElementPaie;
using Rh.Application.Paie.Commands.PreparerPaie;
using Rh.Application.Paie.Commands.RetirerElementPaie;
using Rh.Application.Paie.Commands.ValiderPaie;
using Rh.Application.Paie.Queries.MonBulletinDePaie;
using Rh.Application.Personnel.Commands.EmbaucherEmploye;
using Rh.Application.Personnel.Commands.EnregistrerSortie;
using Rh.Application.Temps.Commands.CloturerFeuillesDHeures;
using Rh.Application.Temps.Commands.DeciderConge;
using Rh.Application.Temps.Commands.DemanderConge;
using Rh.Application.Temps.Commands.SoumettreMaFeuille;
using Rh.Application.Temps.Commands.ValiderFeuilleDHeures;
using Rh.Application;
using Rh.Domain.Contrats;
using Rh.Domain.Paie;
using Rh.Domain.Temps;
using Rh.Tests.Application.Fakes;
using static Rh.Tests.Application.Fakes.RhDeTest;
using V1 = Rh.Contracts.V1;

namespace Rh.Tests.Application;

public sealed class PaieTests : IDisposable
{
    private readonly ApplicationDeTest _app = Creer();
    private readonly Guid _compte = Guid.CreateVersion7();

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task Les_seances_faites_par_le_vacataire_deviennent_son_salaire_du_mois()
    {
        var vacataire = await Embaucher(TypeContrat.Vacataire, taux: 3_000);
        _app.Utilisateur.Devient(Ecole, Roles.Censeur);
        (await _app.Envoyer(new AffecterEnseignantCommand(vacataire, Guid.CreateVersion7(), "MATHS", Guid.CreateVersion7()))).IsSuccess.ShouldBeTrue();
        _app.Publicateur.De<V1.EnseignantAffecte>().ShouldHaveSingleItem().UtilisateurId.ShouldBe(_compte);

        var seance = new VieScolaire.Contracts.V1.SeanceEffectuee(Guid.CreateVersion7(), Guid.CreateVersion7(), vacataire, "MATHS", new DateOnly(2026, 10, 5), 120);
        await Recevoir(seance);
        await Recevoir(seance);
        await Recevoir(seance with { SeanceId = Guid.CreateVersion7(), Date = new DateOnly(2026, 10, 12), DureeMinutes = 60 });

        var feuille = _app.Service<FeuillesEnMemoire>().Tous.ShouldHaveSingleItem();
        feuille.TotalMinutes.ShouldBe(180);
        _app.Utilisateur.Devient(Ecole, Roles.Directeur);
        (await _app.Envoyer(new ValiderFeuilleDHeuresCommand(feuille.Id.Value))).IsSuccess.ShouldBeTrue();

        _app.Utilisateur.Devient(Ecole, Roles.Comptable);
        (await _app.Envoyer(new PreparerPaieCommand(2026, 10))).Value.ShouldBe(1);
        _app.Utilisateur.Devient(Ecole, Roles.Directeur);
        (await _app.Envoyer(new ValiderPaieCommand(2026, 10))).IsSuccess.ShouldBeTrue();

        var paie = _app.Publicateur.De<V1.PaieValidee>().ShouldHaveSingleItem();
        paie.MasseSalariale.ShouldBe(9_000);
        _app.Utilisateur.Devient(Ecole, Roles.Enseignant);
        _app.Utilisateur.Id = _compte;
        (await _app.Envoyer(new MonBulletinDePaieQuery(2026, 10))).Value.Nom.ShouldBe("bulletin-2026-10.pdf");
    }

    [Fact]
    public async Task Le_vacataire_soumet_sa_feuille_puis_les_primes_et_retenues_se_retirent_avant_validation()
    {
        var vacataire = await Embaucher(TypeContrat.Vacataire, taux: 3_000);
        await Recevoir(new VieScolaire.Contracts.V1.SeanceEffectuee(Guid.CreateVersion7(), Guid.CreateVersion7(), vacataire, "MATHS", new DateOnly(2026, 10, 5), 120));
        _app.Utilisateur.Devient(Ecole, Roles.Enseignant);
        _app.Utilisateur.Id = _compte;

        (await _app.Envoyer(new SoumettreMaFeuilleCommand(2026, 10))).IsSuccess.ShouldBeTrue();
        (await _app.Envoyer(new SoumettreMaFeuilleCommand(2026, 11))).Error.ShouldBe(RhErrors.FeuilleIntrouvable);
        _app.Service<FeuillesEnMemoire>().Tous.Single().Statut.ShouldBe(StatutFeuille.Soumise);

        _app.Utilisateur.Devient(Ecole, Roles.Directeur);
        (await _app.Envoyer(new ValiderFeuilleDHeuresCommand(_app.Service<FeuillesEnMemoire>().Tous.Single().Id.Value))).IsSuccess.ShouldBeTrue();
        _app.Utilisateur.Devient(Ecole, Roles.Comptable);
        (await _app.Envoyer(new PreparerPaieCommand(2026, 10))).Value.ShouldBe(1);
        (await _app.Envoyer(new AjouterElementPaieCommand(2026, 10, vacataire, true, "Prime d'examen", 5_000))).IsSuccess.ShouldBeTrue();
        (await _app.Envoyer(new AjouterElementPaieCommand(2026, 10, vacataire, false, "Retard", 1_000))).IsSuccess.ShouldBeTrue();

        var bulletin = _app.Service<PeriodesEnMemoire>().Tous.Single().Bulletins.Single();
        bulletin.Net.Amount.ShouldBe(10_000);
        (await _app.Envoyer(new RetirerElementPaieCommand(2026, 10, vacataire, bulletin.Retenues.Single().Id.Value))).IsSuccess.ShouldBeTrue();
        (await _app.Envoyer(new RetirerElementPaieCommand(2026, 10, vacataire, Guid.CreateVersion7()))).Error.ShouldBe(PaieErrors.ElementIntrouvable);
        bulletin.Net.Amount.ShouldBe(11_000);
    }

    [Fact]
    public async Task Les_avances_sont_plafonnees_retenues_sur_le_net_et_hors_de_la_masse_salariale()
    {
        var titulaire = await Embaucher(TypeContrat.Titulaire, salaire: 250_000);
        var vacataire = await Embaucher(TypeContrat.Vacataire, taux: 3_000, compte: Guid.CreateVersion7());
        await Recevoir(new VieScolaire.Contracts.V1.SeanceEffectuee(Guid.CreateVersion7(), Guid.CreateVersion7(), vacataire, "MATHS", new DateOnly(2026, 10, 5), 180));
        _app.Utilisateur.Devient(Ecole, Roles.Directeur);
        (await _app.Envoyer(new ValiderFeuilleDHeuresCommand(_app.Service<FeuillesEnMemoire>().Tous.Single().Id.Value))).IsSuccess.ShouldBeTrue();

        _app.Utilisateur.Devient(Ecole, Roles.Comptable);
        (await _app.Envoyer(new PreparerPaieCommand(2026, 10, PlafondAvancePourcentage: 40))).Value.ShouldBe(2);
        (await _app.Envoyer(new PreparerPaieCommand(2026, 10, PlafondAvancePourcentage: 40))).Value.ShouldBe(0);

        // Plafond : 40 % de 250 000 = 100 000, en une ou plusieurs avances.
        _app.Utilisateur.Devient(Ecole, Roles.Directeur);
        (await _app.Envoyer(new AccorderAvanceCommand(2026, 10, titulaire, 60_000, new DateOnly(2026, 10, 10)))).IsSuccess.ShouldBeTrue();
        (await _app.Envoyer(new AccorderAvanceCommand(2026, 10, titulaire, 40_000, new DateOnly(2026, 10, 15)))).IsSuccess.ShouldBeTrue();
        (await _app.Envoyer(new AccorderAvanceCommand(2026, 10, titulaire, 1, new DateOnly(2026, 10, 20)))).Error.ShouldBe(PaieErrors.PlafondAvanceDepasse);
        (await _app.Envoyer(new ValiderPaieCommand(2026, 10))).IsSuccess.ShouldBeTrue();

        var periode = _app.Service<PeriodesEnMemoire>().Tous.ShouldHaveSingleItem();
        periode.Bulletins.Single(b => b.Employe.Value == titulaire).Net.Amount.ShouldBe(150_000);
        periode.Bulletins.Single(b => b.Employe.Value == vacataire).Net.Amount.ShouldBe(9_000);
        var paie = _app.Publicateur.De<V1.PaieValidee>().ShouldHaveSingleItem();
        (paie.MasseSalariale, paie.NombreBulletins).ShouldBe((259_000, 2));
    }

    [Fact]
    public async Task La_sortie_d_un_employe_est_publiee_avec_son_compte_pour_le_retrait_des_roles()
    {
        var employe = await Embaucher(TypeContrat.Vacataire, taux: 3_000);

        (await _app.Envoyer(new EnregistrerSortieCommand(employe, new DateOnly(2027, 7, 31)))).IsSuccess.ShouldBeTrue();
        (await _app.Envoyer(new EnregistrerSortieCommand(employe, new DateOnly(2027, 7, 31)))).IsFailure.ShouldBeTrue();

        var sortie = _app.Publicateur.De<V1.PersonnelSorti>().ShouldHaveSingleItem();
        sortie.UtilisateurId.ShouldBe(_compte);
    }

    [Fact]
    public async Task La_cloture_du_mois_soumet_les_feuilles_en_brouillon_une_seule_fois()
    {
        var vacataire = await Embaucher(TypeContrat.Vacataire, taux: 3_000);
        await Recevoir(new VieScolaire.Contracts.V1.SeanceEffectuee(Guid.CreateVersion7(), Guid.CreateVersion7(), vacataire, "MATHS", new DateOnly(2026, 10, 5), 120));
        _app.Utilisateur.DevientSysteme(Ecole);

        (await _app.Envoyer(new CloturerFeuillesDHeuresCommand(2026, 10))).Value.ShouldBe(1);
        (await _app.Envoyer(new CloturerFeuillesDHeuresCommand(2026, 10))).Value.ShouldBe(0);

        _app.Service<FeuillesEnMemoire>().Tous.ShouldHaveSingleItem().Statut.ShouldBe(StatutFeuille.Soumise);
    }

    [Fact]
    public async Task Un_conge_demande_par_l_employe_est_accorde_par_la_direction()
    {
        await Embaucher(TypeContrat.Titulaire, salaire: 250_000);
        _app.Utilisateur.Devient(Ecole, Roles.Enseignant);
        _app.Utilisateur.Id = _compte;
        var conge = (await _app.Envoyer(new DemanderCongeCommand(TypeCongeDto.Annuel, new DateOnly(2026, 12, 21), new DateOnly(2026, 12, 31)))).Value;

        _app.Utilisateur.Devient(Ecole, Roles.Directeur);
        (await _app.Envoyer(new DeciderCongeCommand(conge, true))).IsSuccess.ShouldBeTrue();

        _app.Publicateur.De<V1.CongeAccorde>().ShouldHaveSingleItem().Type.ShouldBe("Annuel");
    }

    private async Task<Guid> Embaucher(TypeContrat type, long? salaire = null, long? taux = null, Guid? compte = null)
    {
        _app.Utilisateur.Devient(Ecole, Roles.Directeur);
        var employe = (await _app.Envoyer(new EmbaucherEmployeCommand("Sossou", "Awa", TypePosteDto.Enseignant, new DateOnly(2026, 9, 1), compte ?? _compte))).Value;
        (await _app.Envoyer(new SignerContratCommand(employe, type.VersDto(), new DateOnly(2026, 9, 1), null, salaire, taux))).IsSuccess.ShouldBeTrue();
        _app.Publicateur.De<V1.PersonnelEmbauche>().Last().TypePoste.ShouldBe("Enseignant");
        return employe;
    }

    private async Task Recevoir<T>(T evenement)
    {
        _app.Utilisateur.DevientSysteme(Ecole);
        var contexte = new IntegrationEventContext(Guid.CreateVersion7(), typeof(T).Name, 1, DateTime.UtcNow, Ecole, "test", "correlation");
        await _app.Service<IIntegrationEventHandler<T>>().HandleAsync(evenement, contexte, CancellationToken.None);
        await _app.Service<IUnitOfWork>().SaveChangesAsync(CancellationToken.None);
    }
}
