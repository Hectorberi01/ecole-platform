using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Examens.Commands.RetirerCandidat;

[Autoriser(Roles.Secretaire)]
public sealed record RetirerCandidatCommand(Guid CandidatureId) : ICommand<Result>;
