using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Reporting.Application.Abstractions;

namespace Reporting.Application.Reconstructions;

[Autoriser(Roles.AdminPlateforme)]
[SansEcole]
public sealed record ObtenirReconstructionQuery(Guid Id) : IQuery<Result<ReconstructionDto>>;
