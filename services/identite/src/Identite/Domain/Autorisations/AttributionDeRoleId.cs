namespace Identite.Domain.Autorisations;

public readonly record struct AttributionDeRoleId(Guid Value)
{
    public static AttributionDeRoleId Nouveau() => new(Guid.CreateVersion7());
}
