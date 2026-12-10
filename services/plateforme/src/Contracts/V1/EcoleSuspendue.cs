namespace Plateforme.Contracts.V1;

/// <summary>Topic ecole-cliente : connexions de l'école bloquées.</summary>
public sealed record EcoleSuspendue(Guid EcoleId, DateTimeOffset SuspendueLe);
