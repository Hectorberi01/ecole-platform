namespace Rh.Domain.Paie;

public readonly record struct RetenueId(Guid Value)
{
    public static RetenueId Nouveau() => new(Guid.CreateVersion7());
}
