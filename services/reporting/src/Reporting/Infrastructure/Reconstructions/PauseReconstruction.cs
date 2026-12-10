using BuildingBlocks.Messaging.Kafka;

namespace Reporting.Infrastructure.Reconstructions;

/// <summary>Suspend la consommation en direct tant qu'une reconstruction est vivante (lecture en base, cache de 5 s).</summary>
internal sealed class PauseReconstruction(IServiceScopeFactory scopes, TimeProvider temps) : IPauseConsommation
{
    public static readonly TimeSpan Cache = TimeSpan.FromSeconds(5);

    private DateTimeOffset _verifieLe = DateTimeOffset.MinValue;
    private bool _enPause;

    public async ValueTask<bool> EstEnPauseAsync(CancellationToken cancellationToken)
    {
        var maintenant = temps.GetUtcNow();
        if (maintenant - _verifieLe < Cache)
        {
            return _enPause;
        }

        await using var scope = scopes.CreateAsyncScope();
        _enPause = await scope.ServiceProvider.GetRequiredService<ReconstructionsSql>().EnCoursAsync(cancellationToken);
        _verifieLe = maintenant;
        return _enPause;
    }
}
