namespace Finance.Domain.Facturation;

public readonly record struct EcheancierId(Guid Value)
{
    public static EcheancierId Nouveau() => new(Guid.CreateVersion7());
}
