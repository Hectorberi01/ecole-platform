using Evaluation.Domain.Calcul;
using Evaluation.Domain.Notes;
using Evaluation.Domain.Programme;
using Evaluation.Tests.Domain.Builders;

namespace Evaluation.Tests.Domain.Calcul;

public sealed class CalculateurMoyennesTests
{
    private static readonly RegleArrondi DeuxDecimales = RegleArrondi.ParDefaut;

    [Fact]
    public void La_moyenne_matiere_pondere_les_types_d_evaluation()
    {
        var evaluations = new[]
        {
            EvaluationBuilder.AvecNotes(TypeEvaluation.Interrogation, 8m, 5m, Bareme.Depuis(10).Value),
            EvaluationBuilder.AvecNotes(TypeEvaluation.Devoir, 12m, 10m),
            EvaluationBuilder.AvecNotes(TypeEvaluation.Composition, 14m, 8m),
        };

        CalculateurMoyennes.MoyenneMatiere(EvaluationBuilder.Afiavi, evaluations, PoidsTypesEvaluation.ParDefaut, DeuxDecimales)!.Valeur.ShouldBe(14.00m);
    }

    [Fact]
    public void Un_type_sans_note_ne_compte_pas()
    {
        var evaluations = new[] { EvaluationBuilder.AvecNotes(TypeEvaluation.Devoir, 12m, 10m), EvaluationBuilder.AvecNotes(TypeEvaluation.Composition, 15m, 8m) };

        CalculateurMoyennes.MoyenneMatiere(EvaluationBuilder.Afiavi, evaluations, PoidsTypesEvaluation.ParDefaut, DeuxDecimales)!.Valeur.ShouldBe(14.00m);
    }

    [Fact]
    public void Un_eleve_absent_partout_n_a_pas_de_moyenne()
    {
        var evaluations = new[] { EvaluationBuilder.AvecNotes(TypeEvaluation.Devoir, 12m, null) };

        CalculateurMoyennes.MoyenneMatiere(EvaluationBuilder.Koffi, evaluations, PoidsTypesEvaluation.ParDefaut, DeuxDecimales).ShouldBeNull();
    }

    [Fact]
    public void La_moyenne_generale_pondere_par_les_coefficients()
    {
        var moyenne = CalculateurMoyennes.MoyenneGenerale(
            [(Moyenne.FromValue(15m), Coefficient.Depuis(4).Value), (Moyenne.FromValue(10m), Coefficient.Depuis(1).Value), (null, Coefficient.Depuis(3).Value)],
            DeuxDecimales);

        moyenne!.Valeur.ShouldBe(14.00m);
    }

    [Theory]
    [InlineData(ModeArrondi.AuPlusProche, 2, 12.35)]
    [InlineData(ModeArrondi.Inferieur, 1, 12.3)]
    [InlineData(ModeArrondi.Superieur, 0, 13)]
    public void La_regle_d_arrondi_de_l_ecole_s_applique(ModeArrondi mode, int decimales, decimal attendu)
    {
        RegleArrondi.Depuis(decimales, mode).Value.Arrondir(12.345m).ShouldBe(attendu);
    }

    [Fact]
    public void Les_ex_aequo_partagent_le_rang_et_le_suivant_est_saute()
    {
        var rangs = CalculateurMoyennes.Rangs(new Dictionary<Guid, Moyenne>
        {
            [Guid.Parse("00000000-0000-0000-0000-000000000001")] = Moyenne.FromValue(15m),
            [Guid.Parse("00000000-0000-0000-0000-000000000002")] = Moyenne.FromValue(12m),
            [Guid.Parse("00000000-0000-0000-0000-000000000003")] = Moyenne.FromValue(12m),
            [Guid.Parse("00000000-0000-0000-0000-000000000004")] = Moyenne.FromValue(9m),
        });

        rangs.Values.Select(r => r.Position).Order().ShouldBe([1, 2, 2, 4]);
        rangs[Guid.Parse("00000000-0000-0000-0000-000000000002")].ExAequo.ShouldBeTrue();
    }

    [Fact]
    public void La_moyenne_annuelle_combine_les_periodes_des_deux_ecoles()
    {
        CalculateurMoyennes.MoyenneAnnuelle([Moyenne.FromValue(11m), Moyenne.FromValue(12.5m), Moyenne.FromValue(14m)], DeuxDecimales)!.Valeur.ShouldBe(12.50m);
    }

    [Fact]
    public void Une_regle_a_trois_decimales_est_refusee()
    {
        RegleArrondi.Depuis(3, ModeArrondi.Inferieur).Error.ShouldBe(CalculErrors.RegleInvalide);
    }
}
