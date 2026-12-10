namespace Administratif.Domain.Archives;

public readonly record struct DossierArchiveId(Guid Value)
{
    public static DossierArchiveId Nouveau() => new(Guid.CreateVersion7());
}
