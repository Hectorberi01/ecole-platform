using Administratif.Application;
using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using Administratif.Application.Queries.Ping;
using Microsoft.Extensions.DependencyInjection;

namespace Administratif.Tests.Application;

public sealed class PingQueryTests
{
    [Fact]
    public async Task Le_ping_renvoie_le_service_et_le_tenant_resolu()
    {
        var tenant = Guid.CreateVersion7();
        var services = new ServiceCollection()
            .AddLogging()
            .AddSingleton<IUnitOfWork, NoUnitOfWork>()
            .AddSingleton<IUtilisateurCourant>(new UtilisateurDeTest { EcoleId = tenant })
            .AddAdministratifApplication();
        using var scope = services.BuildServiceProvider().CreateScope();

        var response = await scope.ServiceProvider.GetRequiredService<ISender>().Send(new PingQuery(), TestContext.Current.CancellationToken);

        response.ShouldBe(new PingResponse("administratif", tenant));
    }

    private sealed class NoUnitOfWork : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => Task.FromResult(0);
    }
}
