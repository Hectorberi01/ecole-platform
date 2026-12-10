namespace Identite.Contracts.V1;

/// <summary>Topic ecole : les utilisateurs de l'école ne peuvent plus se connecter.</summary>
public sealed record EcoleSuspendue(Guid EcoleId, DateTimeOffset SuspendueLe);
