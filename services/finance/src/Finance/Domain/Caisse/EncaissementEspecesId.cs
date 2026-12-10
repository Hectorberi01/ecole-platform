namespace Finance.Domain.Caisse;

public readonly record struct EncaissementEspecesId(Guid Value)
{
    public static EncaissementEspecesId Nouveau() => new(Guid.CreateVersion7());
}
