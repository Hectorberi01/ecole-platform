using FluentValidation;

namespace Scolarite.Application.Eleves.Commands.ChangerPhotoEleve;

internal sealed class ChangerPhotoEleveValidator : AbstractValidator<ChangerPhotoEleveCommand>
{
    public const long TailleMaximale = 2 * 1024 * 1024;

    public ChangerPhotoEleveValidator()
    {
        RuleFor(c => c.NomFichier).NotEmpty().Must(n => ChangerPhotoEleveHandler.TypeDe(n) is not null).WithMessage("Photo : JPG ou PNG.");
        RuleFor(c => c.Photo).Must(s => !s.CanSeek || s.Length <= TailleMaximale).WithMessage("Photo : 2 Mo au plus.");
    }
}
