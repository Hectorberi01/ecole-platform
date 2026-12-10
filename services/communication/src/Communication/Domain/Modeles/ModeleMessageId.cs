namespace Communication.Domain.Modeles;

public readonly record struct ModeleMessageId(Guid Value)
{
    public static ModeleMessageId Nouveau() => new(Guid.CreateVersion7());
}
