namespace Plateforme.Domain.Support;

public readonly record struct AccesAssistanceId(Guid Value)
{
    public static AccesAssistanceId Nouveau() => new(Guid.CreateVersion7());
}
