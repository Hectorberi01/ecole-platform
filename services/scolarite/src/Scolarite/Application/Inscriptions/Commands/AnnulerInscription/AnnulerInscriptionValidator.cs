using FluentValidation;

namespace Scolarite.Application.Inscriptions.Commands.AnnulerInscription;

internal sealed class AnnulerInscriptionValidator : AbstractValidator<AnnulerInscriptionCommand>
{
    public AnnulerInscriptionValidator() => RuleFor(c => c.Motif).NotEmpty().MaximumLength(500);
}
