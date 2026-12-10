namespace Scolarite.Contracts.V1;

/// <summary>
/// Topic inscription : instantané mensuel de l'effectif d'une année, pour le rapprochement de la facture SaaS.
/// Facturables : élèves dont une inscription a été validée et n'est pas partie par transfert (annulée après validation comprise).
/// Transferes : élèves partis par transfert, à ne plus facturer à cette école.
/// </summary>
public sealed record EffectifConstate(Guid AnneeScolaireId, IReadOnlyList<Guid> Facturables, IReadOnlyList<Guid> Transferes, DateTimeOffset ConstateLe);
