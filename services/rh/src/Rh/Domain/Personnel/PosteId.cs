namespace Rh.Domain.Personnel;

public readonly record struct PosteId(Guid Value)
{
    public static PosteId Nouveau() => new(Guid.CreateVersion7());
}
