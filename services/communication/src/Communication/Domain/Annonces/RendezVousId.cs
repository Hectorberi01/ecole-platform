namespace Communication.Domain.Annonces;

public readonly record struct RendezVousId(Guid Value)
{
    public static RendezVousId Nouveau() => new(Guid.CreateVersion7());
}
