using BuildingBlocks.Application.Validation;
using FluentValidation;

namespace Finance.Application.Tarification.Commands.SaisirGrilleTarifaire;

internal sealed class SaisirGrilleTarifaireValidator : AbstractValidator<SaisirGrilleTarifaireCommand>
{
    public SaisirGrilleTarifaireValidator()
    {
        RuleFor(c => c.Frais).ListeSaisie(50);
        RuleFor(c => c.Reductions).NotNull().Must(r => r.Count <= 20).WithMessage("Au plus 20 réductions.");
    }
}
