namespace Finance.Domain.Recouvrement;

public readonly record struct ActionRelanceId(Guid Value)
{
    public static ActionRelanceId Nouveau() => new(Guid.CreateVersion7());
}
