using FluentValidation;

namespace Identite.Application.Autorisations.Commands.RetirerRole;

internal sealed class RetirerRoleValidator : AbstractValidator<RetirerRoleCommand>
{
    public RetirerRoleValidator()
    {
        RuleFor(c => c.UtilisateurId).NotEmpty();
        RuleFor(c => c.AttributionId).NotEmpty();
    }
}
