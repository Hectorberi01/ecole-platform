using BuildingBlocks.Application.Messaging;

namespace EcoleService.Application.Queries.Ping;

public sealed record PingQuery : IQuery<PingResponse>;
