namespace Communication.Contracts.V1;

/// <summary>Topic modele-message.</summary>
public sealed record ModeleMessageModifie(Guid ModeleMessageId, string Evenement, string Langue, int Version, DateTimeOffset ModifieLe);
