namespace Scolarite.Contracts.V1;

/// <summary>Topic transfert : l'école d'accueil réserve une place dans ClasseId.</summary>
public sealed record TransfertAccepte(Guid DemandeTransfertId, Guid EcoleAccueilId, Guid ClasseId, DateTimeOffset AccepteLe);
