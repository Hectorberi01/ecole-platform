namespace Finance.Domain.Tarification;

public readonly record struct GrilleTarifaireId(Guid Value)
{
    public static GrilleTarifaireId Nouveau() => new(Guid.CreateVersion7());
}
