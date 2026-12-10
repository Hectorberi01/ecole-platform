namespace Rh.Domain.Paie;

public readonly record struct PrimeId(Guid Value)
{
    public static PrimeId Nouveau() => new(Guid.CreateVersion7());
}
