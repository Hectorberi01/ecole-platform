namespace Rh.Domain.Contrats;

public readonly record struct ContratId(Guid Value)
{
    public static ContratId Nouveau() => new(Guid.CreateVersion7());
}
