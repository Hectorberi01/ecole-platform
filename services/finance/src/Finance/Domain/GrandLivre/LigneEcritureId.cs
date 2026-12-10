namespace Finance.Domain.GrandLivre;

public readonly record struct LigneEcritureId(Guid Value)
{
    public static LigneEcritureId Nouveau() => new(Guid.CreateVersion7());
}
