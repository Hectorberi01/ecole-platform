namespace Scolarite.Contracts.V1;

/// <summary>Topic transfert : Elements = parties du dossier transmises (jamais paiements, impayés, sanctions ni données médicales).</summary>
public sealed record DossierTransfere(Guid DemandeTransfertId, IReadOnlyCollection<string> Elements, DateTimeOffset TransfereLe);
