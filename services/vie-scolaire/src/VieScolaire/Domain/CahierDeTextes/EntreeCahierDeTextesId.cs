namespace VieScolaire.Domain.CahierDeTextes;

public readonly record struct EntreeCahierDeTextesId(Guid Value)
{
    public static EntreeCahierDeTextesId Nouveau() => new(Guid.CreateVersion7());
}
