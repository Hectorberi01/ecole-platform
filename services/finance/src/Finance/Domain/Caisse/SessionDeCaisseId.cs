namespace Finance.Domain.Caisse;

public readonly record struct SessionDeCaisseId(Guid Value)
{
    public static SessionDeCaisseId Nouveau() => new(Guid.CreateVersion7());
}
