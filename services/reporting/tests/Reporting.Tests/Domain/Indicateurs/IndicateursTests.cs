using BuildingBlocks.Domain;
using Reporting.Domain.Indicateurs;
using Reporting.Domain.Projections;
using Reporting.Tests.Domain.Builders;

namespace Reporting.Tests.Domain.Indicateurs;

public sealed class IndicateursTests
{
    private static readonly Guid SixiemeA = Guid.CreateVersion7();

    private static IndicateursEcole LesEtoiles()
    {
        var jour = EncaissementsParJour.Ouvrir(Ecoles.LesEtoiles, new DateOnly(2026, 9, 2));
        jour.EnregistrerPaiement(Money.FromXof(200_000));

        var afiavi = SituationFinanciereEleve.Ouvrir(Ecoles.LesEtoiles, Guid.CreateVersion7());
        afiavi.Classer(SixiemeA);
        afiavi.Facturer(Money.FromXof(175_000));
        afiavi.Encaisser(Money.FromXof(175_000));
        var koffi = SituationFinanciereEleve.Ouvrir(Ecoles.LesEtoiles, Guid.CreateVersion7());
        koffi.Classer(SixiemeA);
        koffi.Facturer(Money.FromXof(225_000));
        koffi.Encaisser(Money.FromXof(25_000));
        koffi.SignalerRetard();

        var classe = EffectifClasse.Ouvrir(Ecoles.LesEtoiles, SixiemeA);
        classe.Inscrire(false);
        classe.Inscrire(false);

        var paie = MasseSalarialeMois.Ouvrir(Ecoles.LesEtoiles, 2026, 9);
        paie.Enregistrer(Money.FromXof(100_000), 1);

        var presences = PresencesClasseMois.Ouvrir(Ecoles.LesEtoiles, SixiemeA, 2026, 9);
        presences.EnregistrerAppel(9, 1, 0);

        var resultats = ResultatsClassePeriode.Ouvrir(Ecoles.LesEtoiles, SixiemeA, Guid.CreateVersion7());
        resultats.EnregistrerBulletin(1200);
        resultats.EnregistrerBulletin(800);

        return CalculateurIndicateurs.Calculer(Ecoles.LesEtoiles, [jour], [afiavi, koffi], [classe], [paie], [presences], [resultats]);
    }

    [Fact]
    public void Le_tableau_de_bord_compare_encaisse_et_attendu()
    {
        var indicateurs = LesEtoiles();

        indicateurs.Encaisse.ShouldBe(Money.FromXof(200_000));
        indicateurs.Attendu.ShouldBe(Money.FromXof(400_000));
        indicateurs.TauxRecouvrement.ShouldBe(50m);
    }

    [Fact]
    public void Les_impayes_par_classe_ne_comptent_que_les_eleves_en_retard()
    {
        var indicateurs = LesEtoiles();

        indicateurs.Impayes.ShouldBe(Money.FromXof(200_000));
        indicateurs.ImpayesParClasse[SixiemeA].ShouldBe(Money.FromXof(200_000));
    }

    [Fact]
    public void Le_tableau_de_bord_donne_effectif_masse_salariale_absenteisme_et_reussite()
    {
        var indicateurs = LesEtoiles();

        indicateurs.Effectif.ShouldBe(2);
        indicateurs.RatioMasseSalarialeRecettes.ShouldBe(50m);
        indicateurs.TauxAbsenteisme.ShouldBe(10m);
        indicateurs.TauxReussite.ShouldBe(50m);
    }

    [Fact]
    public void Melanger_les_projections_de_deux_ecoles_est_un_bug()
    {
        var ailleurs = EncaissementsParJour.Ouvrir(Ecoles.Autre, new DateOnly(2026, 9, 2));

        Should.Throw<ArgumentException>(() => CalculateurIndicateurs.Calculer(Ecoles.LesEtoiles, [ailleurs], [], [], [], [], []));
    }

    [Fact]
    public void La_consolidation_du_groupe_recalcule_les_taux_sur_les_totaux()
    {
        var etoiles = LesEtoiles();
        var autre = CalculateurIndicateurs.Calculer(Ecoles.Autre, [], [], [], [], [], []) with { Encaisse = Money.FromXof(100_000), Attendu = Money.FromXof(100_000) };

        var groupe = ConsolidateurGroupe.Consolider([etoiles, autre]);

        groupe.Encaisse.ShouldBe(Money.FromXof(300_000));
        groupe.TauxRecouvrement.ShouldBe(60m);
        groupe.ParEcole.Count.ShouldBe(2);
    }

    [Fact]
    public void Une_ecole_ne_se_consolide_pas_deux_fois()
    {
        var etoiles = LesEtoiles();

        Should.Throw<ArgumentException>(() => ConsolidateurGroupe.Consolider([etoiles, etoiles]));
    }
}
