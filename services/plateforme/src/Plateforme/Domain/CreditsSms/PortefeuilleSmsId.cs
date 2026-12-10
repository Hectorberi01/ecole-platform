namespace Plateforme.Domain.CreditsSms;

public readonly record struct PortefeuilleSmsId(Guid Value)
{
    public static PortefeuilleSmsId Nouveau() => new(Guid.CreateVersion7());
}
