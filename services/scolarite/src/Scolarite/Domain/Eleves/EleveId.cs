namespace Scolarite.Domain.Eleves;

public readonly record struct EleveId(Guid Value)
{
    public static EleveId Nouveau() => new(Guid.CreateVersion7());
}
