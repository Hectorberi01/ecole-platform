using FluentValidation;

namespace Plateforme.Application.Abonnements.Commands.ActiverAbonnement;

internal sealed class ActiverAbonnementValidator : AbstractValidator<ActiverAbonnementCommand>
{
    public ActiverAbonnementValidator()
    {
        RuleFor(c => c.EcoleId).NotEmpty();
        RuleFor(c => c.OffreId).NotEmpty();
        RuleFor(c => c.Debut).NotEmpty();
    }
}
