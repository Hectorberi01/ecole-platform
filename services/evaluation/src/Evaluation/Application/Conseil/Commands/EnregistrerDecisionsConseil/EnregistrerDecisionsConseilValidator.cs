using BuildingBlocks.Application.Validation;
using FluentValidation;

namespace Evaluation.Application.Conseil.Commands.EnregistrerDecisionsConseil;

internal sealed class EnregistrerDecisionsConseilValidator : AbstractValidator<EnregistrerDecisionsConseilCommand>
{
    public EnregistrerDecisionsConseilValidator()
    {
        RuleFor(c => c.Decisions).ListeSaisie(300).SansDoublon(d => d.EleveId);
    }
}
