using BuildingBlocks.Domain;
using Scolarite.Domain.Eleves;

namespace Scolarite.Domain.Mobilite;

public sealed record EleveTransfere(
    DemandeTransfertId DemandeTransfertId, IdentiteEleveId IdentiteEleveId, EcoleId EcoleOrigine, EleveId EleveOrigine, DateTimeOffset OccurredAt) : IDomainEvent;
