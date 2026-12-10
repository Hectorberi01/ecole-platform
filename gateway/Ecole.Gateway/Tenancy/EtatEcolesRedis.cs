using BuildingBlocks.Web.Auth;
using Microsoft.Extensions.Caching.Memory;
using StackExchange.Redis;

namespace Ecole.Gateway.Tenancy;

/// <summary>
/// Lecture de l'ensemble Redis tenu par Identité, mise en cache 30 s par école. Redis indisponible : la requête passe
/// (Identité refuse déjà de renouveler les jetons d'une école suspendue ; un jeton vit 15 min au plus).
/// </summary>
internal sealed class EtatEcolesRedis(IConnectionMultiplexer redis, IMemoryCache cache, ILogger<EtatEcolesRedis> logger) : IEtatEcoles
{
    public static readonly TimeSpan Cache = TimeSpan.FromSeconds(30);

    public async ValueTask<bool> EstSuspendueAsync(Guid ecole, CancellationToken cancellationToken)
    {
        if (cache.TryGetValue(ecole, out bool suspendue))
        {
            return suspendue;
        }

        try
        {
            suspendue = await redis.GetDatabase().SetContainsAsync(EcolesSuspendues.CleRedis, ecole.ToString());
            cache.Set(ecole, suspendue, Cache);
            return suspendue;
        }
        catch (RedisException ex)
        {
            logger.LogWarning(ex, "État des écoles illisible : requête acceptée.");
            return false;
        }
    }
}
