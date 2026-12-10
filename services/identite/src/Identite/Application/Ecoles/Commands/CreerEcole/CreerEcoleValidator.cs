using FluentValidation;
using Identite.Domain.Tenants;

namespace Identite.Application.Ecoles.Commands.CreerEcole;

internal sealed class CreerEcoleValidator : AbstractValidator<CreerEcoleCommand>
{
    public CreerEcoleValidator()
    {
        RuleFor(c => c.EcoleId).NotEmpty();
        RuleFor(c => c.Nom).NotEmpty().MaximumLength(NomEcole.LongueurMaximale);
    }
}
