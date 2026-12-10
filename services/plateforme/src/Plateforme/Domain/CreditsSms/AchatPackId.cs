namespace Plateforme.Domain.CreditsSms;

public readonly record struct AchatPackId(Guid Value)
{
    public static AchatPackId Nouveau() => new(Guid.CreateVersion7());
}
