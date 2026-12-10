namespace Scolarite.Contracts.V1;

/// <summary>Topic transfert.</summary>
public sealed record TransfertAnnule(Guid DemandeTransfertId, DateTimeOffset AnnuleLe);
