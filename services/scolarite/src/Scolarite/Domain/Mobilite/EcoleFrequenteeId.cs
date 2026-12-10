namespace Scolarite.Domain.Mobilite;

public readonly record struct EcoleFrequenteeId(Guid Value)
{
    public static EcoleFrequenteeId Nouveau() => new(Guid.CreateVersion7());
}
