using FluentValidation;

namespace Identite.Application.Autorisations.Commands.AttribuerRole;

internal sealed class AttribuerRoleValidator : AbstractValidator<AttribuerRoleCommand>
{
    public AttribuerRoleValidator()
    {
        RuleFor(c => c.UtilisateurId).NotEmpty();
        RuleFor(c => c.Role).IsInEnum();
    }
}
