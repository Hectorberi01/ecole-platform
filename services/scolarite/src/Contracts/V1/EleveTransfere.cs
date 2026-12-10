namespace Scolarite.Contracts.V1;

/// <summary>Topic transfert : le dossier de l'école d'origine passe en lecture seule.</summary>
public sealed record EleveTransfere(Guid DemandeTransfertId, Guid IdentiteEleveId, Guid EcoleOrigineId, Guid EleveOrigineId, DateTimeOffset TransfereLe);
