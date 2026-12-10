using Evaluation.Domain.Notes;
using Evaluation.Domain.Programme;
using EvaluationNotee = Evaluation.Domain.Notes.Evaluation;

namespace Evaluation.Tests.Domain.Builders;

public static class EvaluationBuilder
{
    public static readonly Guid Enseignant = Guid.Parse("0193a5b0-7c1e-7a00-8000-0000000000b1");
    public static readonly Guid SixiemeA = Guid.Parse("0193a5b0-7c1e-7a00-8000-0000000000c1");
    public static readonly Guid Trimestre1 = Guid.Parse("0193a5b0-7c1e-7a00-8000-0000000000d1");
    public static readonly Guid Afiavi = Guid.Parse("0193a5b0-7c1e-7a00-8000-0000000000e1");
    public static readonly Guid Koffi = Guid.Parse("0193a5b0-7c1e-7a00-8000-0000000000e2");

    public static CodeMatiere Maths => CodeMatiere.Depuis("MATHS").Value;

    public static EvaluationNotee Planifiee(TypeEvaluation type = TypeEvaluation.Devoir, Bareme? bareme = null) =>
        EvaluationNotee.Planifier(Ecoles.LesEtoiles, SixiemeA, Maths, Trimestre1, type, new DateOnly(2026, 10, 5), bareme ?? Bareme.Sur20, Enseignant, enseignantAffecte: true).Value;

    public static EvaluationNotee AvecNotes(TypeEvaluation type, decimal? afiavi, decimal? koffi, Bareme? bareme = null)
    {
        var evaluation = Planifiee(type, bareme);
        evaluation.SaisirNotes(Enseignant, [(Afiavi, afiavi), (Koffi, koffi)], Horloge.Au(2026, 10, 5)).IsSuccess.ShouldBeTrue();
        evaluation.ClearDomainEvents();
        return evaluation;
    }
}
