using FluentValidation;

namespace Scolarite.Application.Referentiel.Commands.OuvrirAnneeScolaire;

internal sealed class OuvrirAnneeScolaireValidator : AbstractValidator<OuvrirAnneeScolaireCommand>
{
    public OuvrirAnneeScolaireValidator()
    {
        RuleFor(c => c.Fin).GreaterThan(c => c.Debut);
        RuleFor(c => c.TypePeriode).IsInEnum();
        RuleFor(c => c.Periodes).NotEmpty();
    }
}
