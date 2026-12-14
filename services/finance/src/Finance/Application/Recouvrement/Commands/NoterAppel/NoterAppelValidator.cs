using FluentValidation;

namespace Finance.Application.Recouvrement.Commands.NoterAppel;

internal sealed class NoterAppelValidator : AbstractValidator<NoterAppelCommand>
{
    public NoterAppelValidator()
    {
        RuleFor(c => c.DossierId).NotEmpty();
        RuleFor(c => c.Resultat).IsInEnum();
        RuleFor(c => c.Note).MaximumLength(500);
    }
}
