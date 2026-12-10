using FluentValidation;

namespace Communication.Application.Preferences.Commands.ModifierPreferences;

internal sealed class ModifierPreferencesValidator : AbstractValidator<ModifierPreferencesCommand>
{
    public ModifierPreferencesValidator()
    {
        RuleFor(c => c.Choix).NotNull().Must(c => c.Count <= 100).WithMessage("Au plus 100 choix.");
    }
}
