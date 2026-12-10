namespace Plateforme.Domain.EcolesClientes;

public readonly record struct ContactEcoleId(Guid Value)
{
    public static ContactEcoleId Nouveau() => new(Guid.CreateVersion7());
}
