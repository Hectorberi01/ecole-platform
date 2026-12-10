namespace Scolarite.Domain.Mobilite;

public readonly record struct DemandeTransfertId(Guid Value)
{
    public static DemandeTransfertId Nouveau() => new(Guid.CreateVersion7());
}
