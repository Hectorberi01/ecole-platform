namespace BuildingBlocks.Domain;

/// <summary>Identifiant d'une école cliente : c'est le tenant de toutes ses données.</summary>
public readonly record struct EcoleId(Guid Value)
{
    public static EcoleId Nouveau() => new(Guid.CreateVersion7());

    public override string ToString() => Value.ToString();
}
