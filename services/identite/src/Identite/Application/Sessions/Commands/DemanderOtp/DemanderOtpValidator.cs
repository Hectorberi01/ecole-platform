using FluentValidation;

namespace Identite.Application.Sessions.Commands.DemanderOtp;

internal sealed class DemanderOtpValidator : AbstractValidator<DemanderOtpCommand>
{
    public DemanderOtpValidator() => RuleFor(c => c.Telephone).NotEmpty().MaximumLength(30);
}
