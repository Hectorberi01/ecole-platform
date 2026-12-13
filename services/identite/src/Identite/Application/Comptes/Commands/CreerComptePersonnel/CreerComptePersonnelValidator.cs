using FluentValidation;
using Identite.Domain.Comptes;

namespace Identite.Application.Comptes.Commands.CreerComptePersonnel;

internal sealed class CreerComptePersonnelValidator : AbstractValidator<CreerComptePersonnelCommand>
{
    public const int LongueurMinimaleMotDePasse = 12;

    public CreerComptePersonnelValidator()
    {
        RuleFor(c => c.Nom).NotEmpty().MaximumLength(NomAffiche.LongueurMaximale);
        RuleFor(c => c.Email).NotEmpty().MaximumLength(Email.LongueurMaximale);
        RuleFor(c => c.MotDePasseInitial).NotEmpty().MinimumLength(LongueurMinimaleMotDePasse).MaximumLength(200);
        RuleFor(c => c.Role).IsInEnum();
        RuleFor(c => c.Telephone).MaximumLength(30);
    }
}
