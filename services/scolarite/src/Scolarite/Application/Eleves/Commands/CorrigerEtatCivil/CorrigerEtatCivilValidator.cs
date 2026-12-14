using FluentValidation;
using Scolarite.Domain.Eleves;

namespace Scolarite.Application.Eleves.Commands.CorrigerEtatCivil;

internal sealed class CorrigerEtatCivilValidator : AbstractValidator<CorrigerEtatCivilCommand>
{
    public CorrigerEtatCivilValidator()
    {
        RuleFor(c => c.Nom).NotEmpty().MaximumLength(EtatCivil.LongueurMaximale);
        RuleFor(c => c.Prenoms).NotEmpty().MaximumLength(EtatCivil.LongueurMaximale);
        RuleFor(c => c.Sexe).IsInEnum();
        RuleFor(c => c.DateNaissance).NotEmpty();
        RuleFor(c => c.LieuNaissance).MaximumLength(EtatCivil.LongueurMaximale);
    }
}
