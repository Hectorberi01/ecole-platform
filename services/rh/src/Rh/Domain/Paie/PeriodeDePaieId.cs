namespace Rh.Domain.Paie;

public readonly record struct PeriodeDePaieId(Guid Value)
{
    public static PeriodeDePaieId Nouveau() => new(Guid.CreateVersion7());
}
