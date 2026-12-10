using BuildingBlocks.Domain;
using Reporting.Domain.Projections;
using Reporting.Tests.Domain.Builders;

namespace Reporting.Tests.Domain.Projections;

public sealed class ProjectionsTests
{
    [Fact]
    public void Un_recu_annule_diminue_l_encaisse_du_jour()
    {
        var jour = EncaissementsParJour.Ouvrir(Ecoles.LesEtoiles, new DateOnly(2026, 9, 2));

        jour.EnregistrerPaiement(Money.FromXof(25_000));
        jour.EnregistrerPaiement(Money.FromXof(50_000));
        jour.EnregistrerAnnulation(Money.FromXof(25_000));

        jour.Net.ShouldBe(Money.FromXof(50_000));
        jour.Paiements.ShouldBe(2);
    }

    [Fact]
    public void Un_eleve_est_en_impaye_s_il_a_un_retard_et_un_reste_du()
    {
        var situation = SituationFinanciereEleve.Ouvrir(Ecoles.LesEtoiles, Guid.CreateVersion7());
        situation.Facturer(Money.FromXof(175_000));
        situation.Encaisser(Money.FromXof(25_000));

        situation.EstEnImpaye.ShouldBeFalse();
        situation.SignalerRetard();

        situation.EstEnImpaye.ShouldBeTrue();
        situation.ResteDu.ShouldBe(Money.FromXof(150_000));
    }

    [Fact]
    public void Les_echeances_annulees_au_depart_ne_sont_plus_dues()
    {
        var situation = SituationFinanciereEleve.Ouvrir(Ecoles.LesEtoiles, Guid.CreateVersion7());
        situation.Facturer(Money.FromXof(175_000));
        situation.Encaisser(Money.FromXof(75_000));

        situation.AnnulerEcheances(Money.FromXof(100_000));

        situation.ResteDu.ShouldBe(Money.FromXof(0));
    }

    [Fact]
    public void L_effectif_suit_inscriptions_reinscriptions_et_transferts()
    {
        var classe = EffectifClasse.Ouvrir(Ecoles.LesEtoiles, Guid.CreateVersion7());

        classe.Inscrire(parTransfert: false);
        classe.Inscrire(parTransfert: true);
        classe.Reinscrire();
        classe.Retirer(parTransfert: true);

        (classe.Effectif, classe.Nouveaux, classe.Reinscrits, classe.ArrivesParTransfert, classe.PartisParTransfert).ShouldBe((2, 1, 1, 1, 1));
    }

    [Fact]
    public void Le_taux_d_absenteisme_rapporte_les_absents_aux_eleves_appeles()
    {
        var mois = PresencesClasseMois.Ouvrir(Ecoles.LesEtoiles, Guid.CreateVersion7(), 2026, 10);
        mois.TauxAbsenteisme.ShouldBe(0m);

        mois.EnregistrerAppel(38, 2, 0);
        mois.EnregistrerAppel(39, 0, 1);

        mois.TauxAbsenteisme.ShouldBe(2.5m);
    }

    [Fact]
    public void Une_absence_justifiee_ne_compte_plus_dans_le_taux_meme_recue_avant_l_appel()
    {
        var mois = PresencesClasseMois.Ouvrir(Ecoles.LesEtoiles, Guid.CreateVersion7(), 2026, 10);
        mois.JustifierAbsence();
        mois.TauxAbsenteisme.ShouldBe(0m);

        mois.EnregistrerAppel(38, 2, 0);

        mois.AbsencesNonJustifiees.ShouldBe(1);
        mois.TauxAbsenteisme.ShouldBe(2.5m);
    }

    [Fact]
    public void La_reussite_compte_les_moyennes_a_partir_de_10()
    {
        var resultats = ResultatsClassePeriode.Ouvrir(Ecoles.LesEtoiles, Guid.CreateVersion7(), Guid.CreateVersion7());

        resultats.EnregistrerBulletin(1325);
        resultats.EnregistrerBulletin(1000);
        resultats.EnregistrerBulletin(875);
        resultats.EnregistrerBulletin(null);

        resultats.MoyenneClasse.ShouldBe(10.67m);
        resultats.TauxReussite.ShouldBe(66.7m);
    }

    [Fact]
    public void Les_mouvements_par_transfert_donnent_un_solde()
    {
        var mois = MouvementsTransfertMois.Ouvrir(Ecoles.LesEtoiles, 2027, 1);

        mois.EnregistrerEntree();
        mois.EnregistrerEntree();
        mois.EnregistrerSortie();

        mois.Solde.ShouldBe(1);
    }

    [Fact]
    public void Un_mois_de_paie_hors_de_1_a_12_est_un_bug()
    {
        Should.Throw<ArgumentOutOfRangeException>(() => MasseSalarialeMois.Ouvrir(Ecoles.LesEtoiles, 2026, 13));
    }
}
