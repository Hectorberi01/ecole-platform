using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Sessions.Commands.RevoquerSession;

/// <summary>Déconnexion d'un de ses appareils.</summary>
[Autoriser]
[SansEcole]
public sealed record RevoquerSessionCommand(Guid SessionId) : ICommand<Result>;
