using VieScolaire.Domain.EmploiDuTemps;
using VieScolaire.Domain.Presences;
using VieScolaire.Tests.Domain.Builders;

namespace VieScolaire.Tests.Domain.EmploiDuTemps;

public sealed class SeanceTests
{
    [Fact]
    public void Valider_l_appel_leve_AppelValide_et_un_RetardSignale_par_retard()
    {
        var seance = SeanceBuilder.AvecAppel(valide: false);

        seance.ValiderAppel(Horloge.Au(2026, 10, 5)).IsSuccess.ShouldBeTrue();

        var appel = seance.DomainEvents.OfType<AppelValide>().ShouldHaveSingleItem();
        (appel.Presents, appel.Absents, appel.Retards).ShouldBe((1, 1, 1));
        seance.DomainEvents.OfType<RetardSignale>().ShouldHaveSingleItem().Minutes.ShouldBe(10);
    }

    [Fact]
    public void L_appel_se_refait_tant_qu_il_n_est_pas_valide()
    {
        var seance = SeanceBuilder.AvecAppel(valide: false);

        seance.FaireAppel(SeanceBuilder.Enseignant, [(SeanceBuilder.Koffi, EtatPresence.Present, null)], Horloge.Au(2026, 10, 5)).IsSuccess.ShouldBeTrue();

        seance.Appel!.Absents.ShouldBeEmpty();
    }

    [Fact]
    public void Un_appel_valide_ne_change_plus()
    {
        var seance = SeanceBuilder.AvecAppel(valide: true);

        seance.FaireAppel(SeanceBuilder.Enseignant, [(SeanceBuilder.Koffi, EtatPresence.Present, null)], Horloge.Au(2026, 10, 5)).Error.ShouldBe(PresencesErrors.AppelValide);
    }

    [Fact]
    public void Un_retard_sans_minutes_est_refuse()
    {
        SeanceBuilder.Prevue().FaireAppel(SeanceBuilder.Enseignant, [(SeanceBuilder.Ines, EtatPresence.Retard, null)], Horloge.Au(2026, 10, 5)).Error
            .ShouldBe(PresencesErrors.RetardSansMinutes);
    }

    [Fact]
    public void Un_eleve_en_double_a_l_appel_est_refuse()
    {
        SeanceBuilder.Prevue().FaireAppel(
            SeanceBuilder.Enseignant, [(SeanceBuilder.Ines, EtatPresence.Present, null), (SeanceBuilder.Ines, EtatPresence.Absent, null)], Horloge.Au(2026, 10, 5)).Error
            .ShouldBe(PresencesErrors.EleveEnDouble);
    }

    [Fact]
    public void Une_seance_est_effectuee_apres_l_appel_et_leve_SeanceEffectuee_avec_sa_duree()
    {
        var seance = SeanceBuilder.AvecAppel(valide: true);

        seance.Effectuer(Horloge.Au(2026, 10, 5)).IsSuccess.ShouldBeTrue();

        seance.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<SeanceEffectuee>().DureeMinutes.ShouldBe(60);
    }

    [Fact]
    public void Une_seance_sans_appel_valide_n_est_pas_effectuee()
    {
        SeanceBuilder.AvecAppel(valide: false).Effectuer(Horloge.Au(2026, 10, 5)).Error.ShouldBe(EmploiDuTempsErrors.AppelNonValide);
    }

    [Fact]
    public void Une_seance_annulee_n_a_pas_d_appel()
    {
        var seance = SeanceBuilder.Prevue();
        seance.Annuler("Enseignant malade", Horloge.Au(2026, 10, 5)).IsSuccess.ShouldBeTrue();

        seance.FaireAppel(SeanceBuilder.Enseignant, [(SeanceBuilder.Afiavi, EtatPresence.Present, null)], Horloge.Au(2026, 10, 5)).Error.ShouldBe(PresencesErrors.SeanceAnnulee);
        seance.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<SeanceAnnulee>();
    }
}
