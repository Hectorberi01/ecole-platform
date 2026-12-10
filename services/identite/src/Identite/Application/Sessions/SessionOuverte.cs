namespace Identite.Application.Sessions;

/// <summary>Jetons remis à l'appareil. EcoleId nul : plusieurs écoles possibles, l'app en choisit une puis rafraîchit.</summary>
public sealed record SessionOuverte(
    Guid SessionId,
    string JetonAcces,
    DateTimeOffset AccesExpireLe,
    string JetonRafraichissement,
    DateTimeOffset SessionExpireLe,
    Guid? EcoleId,
    IReadOnlyCollection<string> Roles);
