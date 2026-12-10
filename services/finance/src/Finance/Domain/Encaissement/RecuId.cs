namespace Finance.Domain.Encaissement;

public readonly record struct RecuId(Guid Value)
{
    public static RecuId Nouveau() => new(Guid.CreateVersion7());
}
