namespace Plateforme.Contracts.V1;

/// <summary>Topic acces-assistance : l'école voit qui accède à ses données et jusqu'à quand.</summary>
public sealed record AccesAssistanceAccorde(Guid AccesId, Guid EcoleId, Guid AgentId, DateTimeOffset Debut, DateTimeOffset Fin);
