using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Examens.Commands.CloreListeCandidats;

/// <summary>Les candidatures déposées deviennent inscrites ; publie CandidatsInscrits.</summary>
[Autoriser(Roles.Directeur, Roles.Secretaire)]
public sealed record CloreListeCandidatsCommand(Guid SessionId) : ICommand<Result>;
