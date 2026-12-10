using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Examens.Commands.InscrireCandidat;

/// <summary>Avant la date limite ; Serie pour le baccalauréat.</summary>
[Autoriser(Roles.Secretaire)]
public sealed record InscrireCandidatCommand(Guid SessionId, Guid EleveId, string Niveau, string? Serie = null) : ICommand<Result<Guid>>;
