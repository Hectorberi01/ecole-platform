using FluentValidation;

namespace Plateforme.Application.Abonnements.Commands.SuspendreAbonnement;

internal sealed class SuspendreAbonnementValidator : AbstractValidator<SuspendreAbonnementCommand>
{
    public SuspendreAbonnementValidator()
    {
        RuleFor(c => c.EcoleId).NotEmpty();
        RuleFor(c => c.Motif).NotEmpty().MaximumLength(500);
    }
}
