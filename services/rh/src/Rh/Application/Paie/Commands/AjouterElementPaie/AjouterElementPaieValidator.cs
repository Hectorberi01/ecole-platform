using FluentValidation;

namespace Rh.Application.Paie.Commands.AjouterElementPaie;

internal sealed class AjouterElementPaieValidator : AbstractValidator<AjouterElementPaieCommand>
{
    public AjouterElementPaieValidator() => RuleFor(c => c.Libelle).NotEmpty().MinimumLength(2).MaximumLength(150);
}
