namespace Identite.Domain.Sessions;

public readonly record struct SessionId(Guid Value)
{
    public static SessionId Nouveau() => new(Guid.CreateVersion7());
}
