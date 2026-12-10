namespace Identite.Application.Autorisations.Queries.ObtenirMesContextes;

/// <summary>Roles : noms des claims (parent-historique pour un parent en lecture seule).</summary>
public sealed record ContexteDto(Guid EcoleId, string Ecole, bool EcoleActive, IReadOnlyList<string> Roles);
