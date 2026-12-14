namespace Finance.Domain.Encaissement;

public readonly record struct MoyenPaiementId(Guid Value)
{
    public static MoyenPaiementId Nouveau() => new(Guid.CreateVersion7());
}
