namespace Reporting.Application.Queries.Ping;

public sealed record PingResponse(string Service, Guid? TenantId);
