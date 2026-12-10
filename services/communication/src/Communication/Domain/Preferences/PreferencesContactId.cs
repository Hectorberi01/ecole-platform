namespace Communication.Domain.Preferences;

public readonly record struct PreferencesContactId(Guid Value)
{
    public static PreferencesContactId Nouveau() => new(Guid.CreateVersion7());
}
