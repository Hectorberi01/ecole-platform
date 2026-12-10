namespace Identite.Application.Sessions.Commands.ConnexionDev;

public sealed class DemoEcole
{
    public Guid TenantId { get; init; }

    public string Slug { get; init; } = string.Empty;

    public string Nom { get; init; } = string.Empty;
}
