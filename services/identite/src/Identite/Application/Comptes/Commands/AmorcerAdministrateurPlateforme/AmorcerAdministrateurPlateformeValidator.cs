using FluentValidation;
using Identite.Domain.Comptes;

namespace Identite.Application.Comptes.Commands.AmorcerAdministrateurPlateforme;

internal sealed class AmorcerAdministrateurPlateformeValidator : AbstractValidator<AmorcerAdministrateurPlateformeCommand>
{
    public const int LongueurMinimaleMotDePasse = 12;

    public AmorcerAdministrateurPlateformeValidator()
    {
        RuleFor(c => c.Nom).NotEmpty().MaximumLength(NomAffiche.LongueurMaximale);
        RuleFor(c => c.Email).NotEmpty().MaximumLength(Email.LongueurMaximale);
        RuleFor(c => c.MotDePasse).NotEmpty().MinimumLength(LongueurMinimaleMotDePasse).MaximumLength(200);
    }
}
