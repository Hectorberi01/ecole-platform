using BuildingBlocks.Application.Validation;
using FluentValidation;

namespace Administratif.Application.Examens.Commands.EnregistrerResultats;

internal sealed class EnregistrerResultatsValidator : AbstractValidator<EnregistrerResultatsCommand>
{
    public EnregistrerResultatsValidator()
    {
        RuleFor(c => c.Resultats).ListeSaisie(5000).SansDoublon(r => r.EleveId);
    }
}
