namespace Finance.Domain.Encaissement;

public readonly record struct PaiementId(Guid Value)
{
    public static PaiementId Nouveau() => new(Guid.CreateVersion7());
}
