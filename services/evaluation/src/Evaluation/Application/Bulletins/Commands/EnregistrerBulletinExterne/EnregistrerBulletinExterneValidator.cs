using FluentValidation;

namespace Evaluation.Application.Bulletins.Commands.EnregistrerBulletinExterne;

internal sealed class EnregistrerBulletinExterneValidator : AbstractValidator<EnregistrerBulletinExterneCommand>
{
    public const long TailleMaximale = 5 * 1024 * 1024;

    public EnregistrerBulletinExterneValidator()
    {
        RuleFor(c => c.Ecole).NotEmpty().MaximumLength(150);
        RuleFor(c => c.Annee).NotEmpty().MaximumLength(20);
        RuleFor(c => c.Periode).NotEmpty().MaximumLength(100);
        RuleFor(c => c.Classe).NotEmpty().MaximumLength(50);
        RuleFor(c => c.Appreciation).MaximumLength(300);
        RuleFor(c => c.NomScan).NotEmpty().Must(n => n.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) || n.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
                || n.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) || n.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Scan : PDF, JPG ou PNG.");
        RuleFor(c => c.Scan).Must(s => !s.CanSeek || s.Length <= TailleMaximale).WithMessage("Scan : 5 Mo au plus.");
    }
}
