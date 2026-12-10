namespace Administratif.Domain.Examens;

public readonly record struct SessionExamenId(Guid Value)
{
    public static SessionExamenId Nouveau() => new(Guid.CreateVersion7());
}
