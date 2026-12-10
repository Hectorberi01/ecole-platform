namespace Identite.Domain.Sessions;

public readonly record struct DemandeOtpId(Guid Value)
{
    public static DemandeOtpId Nouveau() => new(Guid.CreateVersion7());
}
