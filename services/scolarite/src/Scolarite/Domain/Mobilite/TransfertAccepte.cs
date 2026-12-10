using BuildingBlocks.Domain;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Domain.Mobilite;

public sealed record TransfertAccepte(DemandeTransfertId DemandeTransfertId, EcoleId EcoleAccueil, ClasseId ClasseAccueil, DateTimeOffset OccurredAt) : IDomainEvent;
