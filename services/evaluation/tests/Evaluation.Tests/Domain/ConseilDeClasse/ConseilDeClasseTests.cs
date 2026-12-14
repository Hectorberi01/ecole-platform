using Evaluation.Domain.ConseilDeClasse;
using Evaluation.Tests.Domain.Builders;
using Conseil = Evaluation.Domain.ConseilDeClasse.ConseilDeClasse;

namespace Evaluation.Tests.Domain.ConseilDeClasse;

public sealed class ConseilDeClasseTests
{
    private static Conseil Planifie(bool finDAnnee = false) =>
        Conseil.Planifier(Ecoles.LesEtoiles, EvaluationBuilder.SixiemeA, EvaluationBuilder.Trimestre1, new DateOnly(2026, 12, 17), finDAnnee);

    [Fact]
    public void Les_decisions_sont_publiees_a_la_cloture()
    {
        var conseil = Planifie();

        conseil.PrendreDecision(EvaluationBuilder.Afiavi, TypeDecision.TableauDHonneur, null, Horloge.Au(2026, 12, 17)).IsSuccess.ShouldBeTrue();
        conseil.DomainEvents.ShouldBeEmpty();
        conseil.Cloturer(Horloge.Au(2026, 12, 17)).IsSuccess.ShouldBeTrue();

        conseil.DomainEvents.OfType<DecisionConseilPrise>().ShouldHaveSingleItem().Type.ShouldBe(TypeDecision.TableauDHonneur);
        conseil.DomainEvents.OfType<ConseilDeClasseCloture>().ShouldHaveSingleItem();
    }

    [Fact]
    public void Une_nouvelle_distinction_remplace_la_precedente_et_se_retire()
    {
        var conseil = Planifie();
        conseil.PrendreDecision(EvaluationBuilder.Afiavi, TypeDecision.Encouragements, null, Horloge.Au(2026, 12, 17)).IsSuccess.ShouldBeTrue();
        conseil.PrendreDecision(EvaluationBuilder.Afiavi, TypeDecision.Avertissement, "Conduite", Horloge.Au(2026, 12, 17)).IsSuccess.ShouldBeTrue();

        conseil.PrendreDecision(EvaluationBuilder.Afiavi, TypeDecision.Felicitations, null, Horloge.Au(2026, 12, 17)).IsSuccess.ShouldBeTrue();
        conseil.Decisions.Select(d => d.Type).ShouldBe([TypeDecision.Avertissement, TypeDecision.Felicitations], ignoreOrder: true);

        conseil.RetirerDecision(EvaluationBuilder.Afiavi, CategorieDecision.Sanction).IsSuccess.ShouldBeTrue();
        conseil.Decisions.ShouldHaveSingleItem().Type.ShouldBe(TypeDecision.Felicitations);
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
