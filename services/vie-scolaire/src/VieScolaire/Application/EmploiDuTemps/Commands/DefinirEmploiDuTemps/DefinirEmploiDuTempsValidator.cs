using BuildingBlocks.Application.Validation;
using FluentValidation;

namespace VieScolaire.Application.EmploiDuTemps.Commands.DefinirEmploiDuTemps;

internal sealed class DefinirEmploiDuTempsValidator : AbstractValidator<DefinirEmploiDuTempsCommand>
{
    public DefinirEmploiDuTempsValidator()
    {
        RuleFor(c => c.Creneaux).ListeSaisie(100);
    }
}
