using FluentValidation;

namespace Identite.Application.Ecoles.Commands.ChangerLogoEcole;

internal sealed class ChangerLogoEcoleValidator : AbstractValidator<ChangerLogoEcoleCommand>
{
    public const long TailleMaximale = 1024 * 1024;

    public ChangerLogoEcoleValidator()
    {
        RuleFor(c => c.NomFichier).NotEmpty().Must(n => ChangerLogoEcoleHandler.TypeDe(n) is not null).WithMessage("Logo : PNG ou JPG.");
        RuleFor(c => c.Logo).Must(s => !s.CanSeek || s.Length <= TailleMaximale).WithMessage("Logo : 1 Mo au plus.");
    }
}
