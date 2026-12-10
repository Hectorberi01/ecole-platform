namespace Finance.Domain.Depenses;

public readonly record struct DepenseId(Guid Value)
{
    public static DepenseId Nouveau() => new(Guid.CreateVersion7());
}
