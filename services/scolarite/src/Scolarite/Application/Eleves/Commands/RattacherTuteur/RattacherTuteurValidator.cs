using FluentValidation;

namespace Scolarite.Application.Eleves.Commands.RattacherTuteur;

internal sealed class RattacherTuteurValidator : AbstractValidator<RattacherTuteurCommand>
{
    public RattacherTuteurValidator()
    {
        RuleFor(c => c.EleveId).NotEmpty();
        RuleFor(c => c.Nom).NotEmpty().MaximumLength(100);
        RuleFor(c => c.Prenoms).NotEmpty().MaximumLength(100);
        RuleFor(c => c.Telephone).NotEmpty().MaximumLength(30);
        RuleFor(c => c.Lien).IsInEnum();
    }
}
