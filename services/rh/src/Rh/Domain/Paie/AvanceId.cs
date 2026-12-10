namespace Rh.Domain.Paie;

public readonly record struct AvanceId(Guid Value)
{
    public static AvanceId Nouveau() => new(Guid.CreateVersion7());
}
