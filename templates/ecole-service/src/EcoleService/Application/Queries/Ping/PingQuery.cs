using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;

namespace EcoleService.Application.Queries.Ping;

[Public]
[SansEcole]
public sealed record PingQuery : IQuery<PingResponse>;
