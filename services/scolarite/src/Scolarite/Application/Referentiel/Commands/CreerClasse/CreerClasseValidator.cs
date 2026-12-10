using FluentValidation;

namespace Scolarite.Application.Referentiel.Commands.CreerClasse;

internal sealed class CreerClasseValidator : AbstractValidator<CreerClasseCommand>
{
    public CreerClasseValidator()
    {
        RuleFor(c => c.AnneeScolaireId).NotEmpty();
        RuleFor(c => c.Niveau).IsInEnum();
        RuleFor(c => c.Serie).IsInEnum();
        RuleFor(c => c.Nom).NotEmpty().MaximumLength(50);
    }
}
