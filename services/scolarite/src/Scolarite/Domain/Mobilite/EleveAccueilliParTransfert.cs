using BuildingBlocks.Domain;
using Scolarite.Domain.Eleves;

namespace Scolarite.Domain.Mobilite;

public sealed record EleveAccueilliParTransfert(
    DemandeTransfertId DemandeTransfertId, IdentiteEleveId IdentiteEleveId, EcoleId EcoleAccueil, EleveId EleveAccueil, DateTimeOffset OccurredAt) : IDomainEvent;
