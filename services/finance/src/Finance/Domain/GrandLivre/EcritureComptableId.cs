namespace Finance.Domain.GrandLivre;

public readonly record struct EcritureComptableId(Guid Value)
{
    public static EcritureComptableId Nouveau() => new(Guid.CreateVersion7());
}
