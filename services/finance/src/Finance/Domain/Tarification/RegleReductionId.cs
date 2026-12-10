namespace Finance.Domain.Tarification;

public readonly record struct RegleReductionId(Guid Value)
{
    public static RegleReductionId Nouveau() => new(Guid.CreateVersion7());
}
