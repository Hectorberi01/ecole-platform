namespace Communication.Domain.Quotas;

public readonly record struct QuotaSmsId(Guid Value)
{
    public static QuotaSmsId Nouveau() => new(Guid.CreateVersion7());
}
