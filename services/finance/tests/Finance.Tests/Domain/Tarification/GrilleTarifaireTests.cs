using BuildingBlocks.Domain;
using Finance.Domain.Tarification;
using Finance.Tests.Domain.Builders;

namespace Finance.Tests.Domain.Tarification;

public sealed class GrilleTarifaireTests
{
    [Fact]
    public void Publier_une_grille_leve_GrilleTarifairePubliee_avec_le_total_obligatoire()
    {
        var grille = GrilleBuilder.Sixieme();

        grille.Publier(Temps.Au(2026, 8, 1)).IsSuccess.ShouldBeTrue();

        grille.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<GrilleTarifairePubliee>().TotalObligatoire.ShouldBe(Money.FromXof(175_000));
    }

    [Fact]
    public void Une_grille_sans_frais_d_inscription_ne_se_publie_pas()
    {
        var grille = GrilleTarifaire.Creer(Ecoles.LesEtoiles, GrilleBuilder.Annee, "CM2").Value;
        grille.AjouterFrais(TypeFrais.Scolarite, "Scolarité", Money.FromXof(90_000), 3).IsSuccess.ShouldBeTrue();

        grille.Publier(Temps.Au(2026, 8, 1)).Error.ShouldBe(TarificationErrors.SansFraisDInscription);
    }

    [Fact]
    public void Une_grille_publiee_ne_change_plus()
    {
        var grille = GrilleBuilder.Sixieme();
        grille.Publier(Temps.Au(2026, 8, 1)).IsSuccess.ShouldBeTrue();

        grille.AjouterFrais(TypeFrais.Tenue, "Tenue", Money.FromXof(10_000), 1).Error.ShouldBe(TarificationErrors.GrillePubliee);
    }

    [Fact]
    public void Les_frais_d_inscription_se_paient_en_une_fois()
    {
        var grille = GrilleTarifaire.Creer(Ecoles.LesEtoiles, GrilleBuilder.Annee, "CM2").Value;

        grille.AjouterFrais(TypeFrais.Inscription, "Inscription", Money.FromXof(20_000), 2).Error.ShouldBe(TarificationErrors.InscriptionEnUneFois);
    }

    [Fact]
    public void Deux_frais_du_meme_type_sont_refuses()
    {
        GrilleBuilder.Sixieme().AjouterFrais(TypeFrais.Scolarite, "Encore", Money.FromXof(1_000), 1).Error.ShouldBe(TarificationErrors.FraisEnDouble);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1_000, 0)]
    [InlineData(1_000, 11)]
    public void Un_frais_au_montant_ou_aux_echeances_invalides_est_refuse(long montant, int echeances)
    {
        GrilleTarifaire.Creer(Ecoles.LesEtoiles, GrilleBuilder.Annee, "CM2").Value
            .AjouterFrais(TypeFrais.Scolarite, "Scolarité", Money.FromXof(montant), echeances).Error.ShouldBe(TarificationErrors.LigneInvalide);
    }

    [Fact]
    public void Une_reduction_ne_porte_jamais_sur_l_inscription()
    {
        GrilleBuilder.Sixieme(avecReductions: false)
            .AjouterReduction(TypeReduction.Bourse, Pourcentage.Depuis(100).Value, [TypeFrais.Inscription]).Error.ShouldBe(TarificationErrors.ReductionInvalide);
    }

    [Fact]
    public void La_reduction_de_fratrie_commence_au_deuxieme_enfant()
    {
        GrilleBuilder.Sixieme(avecReductions: false)
            .AjouterReduction(TypeReduction.Fratrie, Pourcentage.Depuis(10).Value, [TypeFrais.Scolarite], rangMinimal: 1).Error.ShouldBe(TarificationErrors.ReductionInvalide);
    }

    [Fact]
    public void L_aine_paie_le_plein_tarif_sans_les_frais_facultatifs()
    {
        var frais = CalculateurReductions.Calculer(GrilleBuilder.Sixieme(), GrilleBuilder.Aine);

        frais.Select(f => f.Type).ShouldBe([TypeFrais.Inscription, TypeFrais.Scolarite]);
        frais.Sum(f => f.Net.Amount).ShouldBe(175_000);
    }

    [Fact]
    public void Le_deuxieme_enfant_a_la_reduction_de_fratrie_sur_la_scolarite()
    {
        var frais = CalculateurReductions.Calculer(GrilleBuilder.Sixieme(), new SituationEleve(2, false, false, []));

        var scolarite = frais.Single(f => f.Type == TypeFrais.Scolarite);
        scolarite.Net.ShouldBe(Money.FromXof(135_000));
        scolarite.Reduction.ShouldBe(TypeReduction.Fratrie);
        frais.Single(f => f.Type == TypeFrais.Inscription).Net.ShouldBe(Money.FromXof(25_000));
    }

    [Fact]
    public void Les_reductions_ne_se_cumulent_pas_la_plus_forte_s_applique()
    {
        var frais = CalculateurReductions.Calculer(GrilleBuilder.Sixieme(), new SituationEleve(2, true, false, [TypeFrais.Cantine]));

        frais.Single(f => f.Type == TypeFrais.Scolarite).Net.ShouldBe(Money.FromXof(75_000));
        frais.Single(f => f.Type == TypeFrais.Cantine).Net.ShouldBe(Money.FromXof(22_500));
    }
}
