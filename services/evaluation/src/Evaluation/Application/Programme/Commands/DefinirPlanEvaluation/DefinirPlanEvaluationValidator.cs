using BuildingBlocks.Application.Validation;
using FluentValidation;

namespace Evaluation.Application.Programme.Commands.DefinirPlanEvaluation;

/// <summary>Forme seulement : une matière en double est refusée par le domaine (MatiereEnDouble).</summary>
internal sealed class DefinirPlanEvaluationValidator : AbstractValidator<DefinirPlanEvaluationCommand>
{
    public const int MatieresMaximum = 30;

    public DefinirPlanEvaluationValidator()
    {
        RuleFor(c => c.Matieres).ListeSaisie(MatieresMaximum);
    }
}
