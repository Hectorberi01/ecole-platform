namespace Communication.Domain.Preferences;

public readonly record struct DesinscriptionId(Guid Value)
{
    public static DesinscriptionId Nouveau() => new(Guid.CreateVersion7());
}
