using FluentValidation;

namespace Communication.Application.Notifications.Commands.EnvoyerNotification;

internal sealed class EnvoyerNotificationValidator : AbstractValidator<EnvoyerNotificationCommand>
{
    public EnvoyerNotificationValidator()
    {
        RuleFor(c => c.Evenement).IsInEnum();
        RuleFor(c => c.Variables).NotNull();
        RuleFor(c => c).Must(c => c.Utilisateur is not null || !string.IsNullOrWhiteSpace(c.Telephone)).WithMessage("Utilisateur ou téléphone obligatoire.");
    }
}
