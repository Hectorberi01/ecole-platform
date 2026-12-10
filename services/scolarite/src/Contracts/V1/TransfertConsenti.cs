namespace Scolarite.Contracts.V1;

/// <summary>Topic transfert : consentement du tuteur (Automatique entre écoles d'un même groupe).</summary>
public sealed record TransfertConsenti(Guid DemandeTransfertId, bool Automatique, DateTimeOffset ConsentiLe);
