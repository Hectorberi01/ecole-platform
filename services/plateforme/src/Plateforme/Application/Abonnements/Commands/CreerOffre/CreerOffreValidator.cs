using FluentValidation;

namespace Plateforme.Application.Abonnements.Commands.CreerOffre;

internal sealed class CreerOffreValidator : AbstractValidator<CreerOffreCommand>
{
    public CreerOffreValidator()
    {
        RuleFor(c => c.Nom).NotEmpty().MaximumLength(60);
        RuleFor(c => c.PrixParEleve).GreaterThan(0);
        RuleFor(c => c.QuotaSmsMensuel).GreaterThanOrEqualTo(0);
    }
}
