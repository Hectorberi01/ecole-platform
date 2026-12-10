namespace Finance.Domain.Encaissement;

public readonly record struct ImputationId(Guid Value)
{
    public static ImputationId Nouveau() => new(Guid.CreateVersion7());
}
