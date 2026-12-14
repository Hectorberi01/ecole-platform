namespace Identite.Domain.Sessions;

public readonly record struct DemandeReinitialisationId(Guid Value)
{
    public static DemandeReinitialisationId Nouveau() => new(Guid.CreateVersion7());
}
