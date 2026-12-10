using BuildingBlocks.Domain;

namespace Scolarite.Domain.Mobilite;

public sealed record TransfertDemande(
    DemandeTransfertId DemandeTransfertId, IdentiteEleveId IdentiteEleveId, EcoleId EcoleOrigine, EcoleId EcoleAccueil, DateTimeOffset OccurredAt) : IDomainEvent;
