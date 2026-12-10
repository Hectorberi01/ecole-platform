namespace Finance.Domain.Tarification;

public readonly record struct LigneFraisId(Guid Value)
{
    public static LigneFraisId Nouveau() => new(Guid.CreateVersion7());
}
