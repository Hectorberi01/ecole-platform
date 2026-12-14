using BuildingBlocks.Application.Validation;
using FluentValidation;

namespace Evaluation.Application.Bulletins.Commands.ApprecierBulletin;

internal sealed class ApprecierBulletinValidator : AbstractValidator<ApprecierBulletinCommand>
{
    public ApprecierBulletinValidator()
    {
        RuleFor(c => c.Matieres).ListeSaisie(40);
    }
}
