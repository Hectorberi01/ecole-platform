using BuildingBlocks.Adapters.Redis;
using BuildingBlocks.Application.Events;
using BuildingBlocks.Web.Auth;
using Identite.Domain.Tenants;
using Identite.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

namespace Identite.Infrastructure.Adapters.Redis;

/// <summary>
/// Tient à jour l'ensemble Redis des écoles suspendues lu par la gateway. Mise à jour à chaque suspension ou réactivation,
/// puis resynchronisée depuis la base toutes les 5 min (une écriture Redis perdue ou une transaction annulée se rattrape).
/// Sans Redis configuré (tests), rien n'est fait.
/// </summary>
internal sealed class RegistreEcolesSuspendues(IServiceProvider services, ILogger<RegistreEcolesSuspendues> logger)
    : IDomainEventHandler<EcoleSuspendue>, IDomainEventHandler<EcoleReactivee>
{
    public Task Handle(EcoleSuspendue domainEvent, CancellationToken cancellationToken) =>
        ModifierAsync(redis => redis.SetAddAsync(EcolesSuspendues.CleRedis, domainEvent.EcoleId.Value.ToString()));

    public Task Handle(EcoleReactivee domainEvent, CancellationToken cancellationToken) =>
        ModifierAsync(redis => redis.SetRemoveAsync(EcolesSuspendues.CleRedis, domainEvent.EcoleId.Value.ToString()));

    /// <summary>Remplace l'ensemble par les écoles suspendues en base (écriture atomique par RENAME).</summary>
    public static async Task SynchroniserAsync(IServiceProvider services, CancellationToken cancellationToken)
    {
        if (!RedisConfigure(services))
        {
            return;
        }

        var suspendues = await services.GetRequiredService<IdentiteDbContext>().Set<Ecole>()
            .Where(e => e.Statut == StatutEcole.Suspendue).Select(e => e.Id).ToListAsync(cancellationToken);
        var redis = services.GetRequiredService<IConnectionMultiplexer>().GetDatabase();
        const string temporaire = EcolesSuspendues.CleRedis + ":maj";
        var transaction = redis.CreateTransaction();
        _ = transaction.KeyDeleteAsync(temporaire);
        if (suspendues.Count > 0)
        {
            _ = transaction.SetAddAsync(temporaire, suspendues.Select(e => (RedisValue)e.Value.ToString()).ToArray());
            _ = transaction.KeyRenameAsync(temporaire, EcolesSuspendues.CleRedis);
        }
        else
        {
            _ = transaction.KeyDeleteAsync(EcolesSuspendues.CleRedis);
        }

        await transaction.ExecuteAsync();
    }

    private static bool RedisConfigure(IServiceProvider services) =>
        !string.IsNullOrEmpty(services.GetService<IConfiguration>()?.GetConnectionString(RedisExtensions.ConnexionRedis));

    private async Task ModifierAsync(Func<IDatabase, Task> modification)
    {
        if (!RedisConfigure(services))
        {
            return;
        }

        try
        {
            await modification(services.GetRequiredService<IConnectionMultiplexer>().GetDatabase());
        }
        catch (RedisException ex)
        {
            // La suspension reste enregistrée en base ; la synchronisation périodique rattrapera Redis.
            logger.LogWarning(ex, "Écoles suspendues : mise à jour Redis reportée à la prochaine synchronisation.");
        }
    }
}
