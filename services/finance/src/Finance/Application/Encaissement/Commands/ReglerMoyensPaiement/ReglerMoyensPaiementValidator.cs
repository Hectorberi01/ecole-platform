using BuildingBlocks.Application.Validation;
using FluentValidation;

namespace Finance.Application.Encaissement.Commands.ReglerMoyensPaiement;

internal sealed class ReglerMoyensPaiementValidator : AbstractValidator<ReglerMoyensPaiementCommand>
{
    public ReglerMoyensPaiementValidator()
    {
        RuleFor(c => c.Moyens).ListeSaisie(3).SansDoublon(m => m.Operateur);
    }
}
