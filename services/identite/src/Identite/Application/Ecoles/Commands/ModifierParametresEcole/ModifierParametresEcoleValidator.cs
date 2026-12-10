using FluentValidation;

namespace Identite.Application.Ecoles.Commands.ModifierParametresEcole;

internal sealed class ModifierParametresEcoleValidator : AbstractValidator<ModifierParametresEcoleCommand>
{
    public ModifierParametresEcoleValidator()
    {
        RuleFor(c => c.TypePeriode).IsInEnum();
        RuleFor(c => c.Devise).NotEmpty().Length(3);
        RuleFor(c => c.Logo).MaximumLength(500);
    }
}
