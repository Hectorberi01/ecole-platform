using Evaluation.Domain.ConseilDeClasse;
using Evaluation.Tests.Domain.Builders;
using Conseil = Evaluation.Domain.ConseilDeClasse.ConseilDeClasse;

namespace Evaluation.Tests.Domain.ConseilDeClasse;

public sealed class ConseilDeClasseTests
{
    private static Conseil Planifie(bool finDAnnee = false) =>
        Conseil.Planifier(Ecoles.LesEtoiles, EvaluationBuilder.SixiemeA, EvaluationBuilder.Trimestre1, new DateOnly(2026, 12, 17), finDAnnee);

    [Fact]
    public void Prendre_une_decision_leve_DecisionConseilPrise()
    {
        var conseil = Planifie();

        conseil.PrendreDecision(EvaluationBuilder.Afiavi, TypeDecision.TableauDHonneur, null, Horloge.Au(2026, 12, 17)).IsSuccess.ShouldBeTrue();

        conseil.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<DecisionConseilPrise>().Type.ShouldBe(TypeDecision.TableauDHonneur);
    }

    [Fact]
    public void Un_eleve_n_a_qu_une_distinction_par_conseil()
    {
        var conseil = Planifie();
        conseil.PrendreDecision(EvaluationBuilder.Afiavi, TypeDecision.Encouragements, null, Horloge.Au(2026, 12, 17)).IsSuccess.ShouldBeTrue();

        conseil.PrendreDecision(EvaluationBuilder.Afiavi, TypeDecision.Felicitations, null, Horloge.Au(2026, 12, 17)).Error.ShouldBe(ConseilDeClasseErrors.DecisionEnDouble);
    }

    [Fact]
    public void Le_redoublement_se_decide_au_conseil_de_fin_d_annee()
    {
        Planifie().PrendreDecision(EvaluationBuilder.Koffi, TypeDecision.Redoublement, null, Horloge.Au(2026, 12, 17)).Error
            .ShouldBe(ConseilDeClasseErrors.OrientationEnCoursDAnnee);
        Planifie(finDAnnee: true).PrendreDecision(EvaluationBuilder.Koffi, TypeDecision.Redoublement, null, Horloge.Au(2027, 7, 1)).IsSuccess.ShouldBeTrue();
    }

    [Fact]
    public void Un_conseil_cloture_ne_prend_plus_de_decision()
    {
        var conseil = Planifie();
        conseil.Cloturer(Horloge.Au(2026, 12, 17)).IsSuccess.ShouldBeTrue();

        conseil.PrendreDecision(EvaluationBuilder.Afiavi, TypeDecision.Blame, "Retards", Horloge.Au(2026, 12, 18)).Error.ShouldBe(ConseilDeClasseErrors.Cloture);
        conseil.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<ConseilDeClasseCloture>();
    }
}
