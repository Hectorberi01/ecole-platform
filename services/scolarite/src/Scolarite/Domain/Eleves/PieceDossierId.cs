namespace Scolarite.Domain.Eleves;

public readonly record struct PieceDossierId(Guid Value)
{
    public static PieceDossierId Nouveau() => new(Guid.CreateVersion7());
}
