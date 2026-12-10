namespace Finance.Domain.Facturation;

public readonly record struct EcheanceId(Guid Value)
{
    public static EcheanceId Nouveau() => new(Guid.CreateVersion7());
}
