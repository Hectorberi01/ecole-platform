namespace VieScolaire.Domain.CahierDeTextes;

public readonly record struct DevoirId(Guid Value)
{
    public static DevoirId Nouveau() => new(Guid.CreateVersion7());
}
