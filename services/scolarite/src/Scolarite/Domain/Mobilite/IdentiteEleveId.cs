namespace Scolarite.Domain.Mobilite;

public readonly record struct IdentiteEleveId(Guid Value)
{
    public static IdentiteEleveId Nouveau() => new(Guid.CreateVersion7());
}
