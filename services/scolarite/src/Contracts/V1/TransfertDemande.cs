namespace Scolarite.Contracts.V1;

/// <summary>Topic transfert : l'école d'accueil demande l'élève.</summary>
public sealed record TransfertDemande(Guid DemandeTransfertId, Guid IdentiteEleveId, Guid EcoleOrigineId, Guid EcoleAccueilId, DateTimeOffset DemandeLe);
