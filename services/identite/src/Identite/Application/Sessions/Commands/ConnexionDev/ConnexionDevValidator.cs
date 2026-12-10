using FluentValidation;

namespace Identite.Application.Sessions.Commands.ConnexionDev;

internal sealed class ConnexionDevValidator : AbstractValidator<ConnexionDevCommand>
{
    public ConnexionDevValidator()
    {
        RuleFor(c => c.Nom).NotEmpty().MaximumLength(100);
        RuleFor(c => c.Roles).NotEmpty();
    }
}
