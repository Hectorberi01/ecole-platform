namespace Finance.Domain.Depenses;

public readonly record struct FournisseurId(Guid Value)
{
    public static FournisseurId Nouveau() => new(Guid.CreateVersion7());
}
