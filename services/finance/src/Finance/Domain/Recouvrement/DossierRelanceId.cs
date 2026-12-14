namespace Finance.Domain.Recouvrement;

public readonly record struct DossierRelanceId(Guid Value)
{
    public static DossierRelanceId Nouveau() => new(Guid.CreateVersion7());
}
