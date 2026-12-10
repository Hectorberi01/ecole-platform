namespace Administratif.Domain.Archives;

public readonly record struct ElementArchiveId(Guid Value)
{
    public static ElementArchiveId Nouveau() => new(Guid.CreateVersion7());
}
