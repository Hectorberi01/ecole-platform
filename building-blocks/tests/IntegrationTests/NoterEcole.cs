using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace BuildingBlocks.IntegrationTests;

[Autoriser(Systeme = true)]
public sealed record NoterEcole(DateTimeOffset Instant) : IRequest<Result>;
