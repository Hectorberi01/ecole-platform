namespace Communication.Domain.Annonces;

public readonly record struct AnnonceId(Guid Value)
{
    public static AnnonceId Nouveau() => new(Guid.CreateVersion7());
}
