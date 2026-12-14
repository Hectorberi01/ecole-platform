using FluentValidation;

namespace Finance.Application.Facturation.Commands.ChoisirFraisFacultatifs;

internal sealed class ChoisirFraisFacultatifsValidator : AbstractValidator<ChoisirFraisFacultatifsCommand>
{
    public ChoisirFraisFacultatifsValidator()
    {
        RuleFor(c => c.Types).NotNull().Must(t => t.Count <= 20).WithMessage("20 frais au plus.");
        RuleForEach(c => c.Types).IsInEnum();
    }
}
