namespace Plateforme.Domain.CreditsSms;

public readonly record struct DebitSmsId(Guid Value)
{
    public static DebitSmsId Nouveau() => new(Guid.CreateVersion7());
}
