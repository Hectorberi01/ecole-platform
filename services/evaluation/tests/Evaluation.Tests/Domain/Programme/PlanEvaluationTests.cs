using Evaluation.Domain.Notes;
using Evaluation.Domain.Programme;
using Evaluation.Tests.Domain.Builders;

namespace Evaluation.Tests.Domain.Programme;

public sealed class PlanEvaluationTests
{
    private static PlanEvaluation Plan() => PlanEvaluation.Creer(Ecoles.LesEtoiles, Guid.CreateVersion7(), "Terminale", "D").Value;

    [Fact]
    public void Ajouter_une_matiere_leve_PlanEvaluationModifie()
    {
        var plan = Plan();

        plan.AjouterMatiere(EvaluationBuilder.Maths, "Mathématiques", Coefficient.Depuis(4).Value, Horloge.Au(2026, 9, 1)).IsSuccess.ShouldBeTrue();

        plan.CoefficientDe(EvaluationBuilder.Maths)!.Valeur.ShouldBe(4);
        plan.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<PlanEvaluationModifie>().Serie.ShouldBe("D");
    }

    [Fact]
    public void Une_matiere_n_apparait_qu_une_fois()
    {
        var plan = Plan();
        plan.AjouterMatiere(EvaluationBuilder.Maths, "Mathématiques", Coefficient.Depuis(4).Value, Horloge.Au(2026, 9, 1)).IsSuccess.ShouldBeTrue();

        plan.AjouterMatiere(CodeMatiere.Depuis("maths").Value, "Maths", Coefficient.Depuis(2).Value, Horloge.Au(2026, 9, 1)).Error.ShouldBe(ProgrammeErrors.MatiereEnDouble);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(11)]
    public void Un_coefficient_hors_de_1_a_10_est_refuse(int coefficient)
    {
        Coefficient.Depuis(coefficient).Error.ShouldBe(ProgrammeErrors.CoefficientInvalide);
    }

    [Fact]
    public void Les_poids_des_evaluations_totalisent_100()
    {
        PoidsTypesEvaluation.Depuis(30, 30, 30).Error.ShouldBe(ProgrammeErrors.PoidsInvalides);
        PoidsTypesEvaluation.Depuis(20, 20, 60).Value.De(TypeEvaluation.Composition).ShouldBe(60);
    }

    [Fact]
    public void Changer_le_coefficient_d_une_matiere_absente_echoue()
    {
        Plan().ChangerCoefficient(EvaluationBuilder.Maths, Coefficient.Depuis(2).Value, Horloge.Au(2026, 9, 1)).Error.ShouldBe(ProgrammeErrors.MatiereIntrouvable);
    }
}
