using System.Collections.Concurrent;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Domain.Results;
using BuildingBlocks.Tenancy;

namespace BuildingBlocks.IntegrationTests;

public sealed class NoterEcoleHandler(ITenantContext tenant) : IRequestHandler<NoterEcole, Result>
{
    public static readonly ConcurrentBag<Guid> Vues = [];

    public Task<Result> Handle(NoterEcole request, CancellationToken cancellationToken)
    {
        Vues.Add(tenant.RequireTenantId());
        return Task.FromResult(Result.Success());
    }
}
