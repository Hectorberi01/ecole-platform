using FluentValidation;

namespace Identite.Application.Sessions.Commands.SeConnecterParMotDePasse;

internal sealed class SeConnecterParMotDePasseValidator : AbstractValidator<SeConnecterParMotDePasseCommand>
{
    public SeConnecterParMotDePasseValidator()
    {
        RuleFor(c => c.Email).NotEmpty().MaximumLength(254);
        RuleFor(c => c.MotDePasse).NotEmpty().MaximumLength(200);
        RuleFor(c => c.AppareilId).NotEmpty();
    }
}
