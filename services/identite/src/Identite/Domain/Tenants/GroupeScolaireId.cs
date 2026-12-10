namespace Identite.Domain.Tenants;

public readonly record struct GroupeScolaireId(Guid Value)
{
    public static GroupeScolaireId Nouveau() => new(Guid.CreateVersion7());
}
