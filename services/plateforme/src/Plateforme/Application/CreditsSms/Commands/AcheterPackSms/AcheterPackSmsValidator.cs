using FluentValidation;

namespace Plateforme.Application.CreditsSms.Commands.AcheterPackSms;

internal sealed class AcheterPackSmsValidator : AbstractValidator<AcheterPackSmsCommand>
{
    public AcheterPackSmsValidator()
    {
        RuleFor(c => c.Credits).GreaterThan(0);
        RuleFor(c => c.Prix).GreaterThanOrEqualTo(0);
    }
}
