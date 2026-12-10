using BuildingBlocks.Application.Validation;
using FluentValidation;

namespace VieScolaire.Application.Presences.Commands.ValiderAppel;

internal sealed class ValiderAppelValidator : AbstractValidator<ValiderAppelCommand>
{
    public ValiderAppelValidator()
    {
        RuleFor(c => c.Presences).ListeSaisie(300).SansDoublon(p => p.EleveId);
    }
}
