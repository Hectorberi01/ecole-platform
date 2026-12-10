using FluentValidation;

namespace Communication.Application.Annonces.Commands.PublierAnnonce;

internal sealed class PublierAnnonceValidator : AbstractValidator<PublierAnnonceCommand>
{
    public PublierAnnonceValidator()
    {
        RuleFor(c => c.Classes).Must(c => c is null || c.Count <= 100).WithMessage("Au plus 100 classes.");
    }
}
