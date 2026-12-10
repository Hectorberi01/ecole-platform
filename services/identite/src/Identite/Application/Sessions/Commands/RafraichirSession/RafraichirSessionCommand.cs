using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Sessions.Commands.RafraichirSession;

/// <summary>Nouveau jeton d'accès (rotation du jeton de rafraîchissement), éventuellement pour une autre école.</summary>
[Public]
[SansEcole]
public sealed record RafraichirSessionCommand(Guid SessionId, string JetonRafraichissement, Guid? EcoleId = null) : ICommand<Result<SessionOuverte>>;
