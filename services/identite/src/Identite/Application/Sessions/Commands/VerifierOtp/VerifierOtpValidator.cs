using FluentValidation;

namespace Identite.Application.Sessions.Commands.VerifierOtp;

internal sealed class VerifierOtpValidator : AbstractValidator<VerifierOtpCommand>
{
    public VerifierOtpValidator()
    {
        RuleFor(c => c.DemandeId).NotEmpty();
        RuleFor(c => c.Code).NotEmpty().Length(6).Must(c => c.All(char.IsAsciiDigit)).WithMessage("Le code contient 6 chiffres.");
        RuleFor(c => c.AppareilId).NotEmpty();
    }
}
