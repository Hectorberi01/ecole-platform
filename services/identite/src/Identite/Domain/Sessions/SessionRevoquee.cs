using BuildingBlocks.Domain;
using Identite.Domain.Comptes;

namespace Identite.Domain.Sessions;

public sealed record SessionRevoquee(SessionId SessionId, UtilisateurId UtilisateurId, DateTimeOffset OccurredAt) : IDomainEvent;
