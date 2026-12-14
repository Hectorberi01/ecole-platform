using FluentValidation;
using Identite.Application.Comptes.Commands.CreerComptePersonnel;

namespace Identite.Application.Sessions.Commands.ChoisirNouveauMotDePasse;

internal sealed class ChoisirNouveauMotDePasseValidator : AbstractValidator<ChoisirNouveauMotDePasseCommand>
{
    public ChoisirNouveauMotDePasseValidator()
    {
        RuleFor(c => c.Code).NotEmpty().Length(6);
        RuleFor(c => c.NouveauMotDePasse)
            .NotEmpty()
            .MinimumLength(CreerComptePersonnelValidator.LongueurMinimaleMotDePasse)
            .WithMessage($"Le mot de passe fait au moins {CreerComptePersonnelValidator.LongueurMinimaleMotDePasse} caractères.")
            .MaximumLength(200);
    }
}
