namespace Scolarite.Domain.Inscriptions;

public readonly record struct InscriptionId(Guid Value)
{
    public static InscriptionId Nouveau() => new(Guid.CreateVersion7());
}
