namespace Scolarite.Contracts.V1;

/// <summary>Topic transfert : l'école d'origine libère l'élève (Automatique entre écoles d'un même groupe).</summary>
public sealed record EleveLibere(Guid DemandeTransfertId, Guid EcoleOrigineId, bool Automatique, DateTimeOffset LibereLe);
