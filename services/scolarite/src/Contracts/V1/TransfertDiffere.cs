namespace Scolarite.Contracts.V1;

/// <summary>Topic transfert : l'école d'origine reporte la libération (le motif reste dans Scolarite).</summary>
public sealed record TransfertDiffere(Guid DemandeTransfertId, DateTimeOffset DiffereLe);
