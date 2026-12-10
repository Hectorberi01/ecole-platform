using StackExchange.Redis;

namespace BuildingBlocks.Adapters.Redis;

/// <summary>Fenêtre fixe Redis : INCR puis EXPIRE au premier appel, atomiques (script Lua).</summary>
internal sealed class LimiteurDebitRedis(IConnectionMultiplexer redis) : ILimiteurDebit
{
    private const string Script = """
        local n = redis.call('INCR', KEYS[1])
        if n == 1 then redis.call('PEXPIRE', KEYS[1], ARGV[1]) end
        return n
        """;

    public async Task<bool> AutoriserAsync(string cle, int limite, TimeSpan fenetre)
    {
        var compte = (long)await redis.GetDatabase().ScriptEvaluateAsync(Script, [new RedisKey($"limite:{cle}")], [(long)fenetre.TotalMilliseconds]);
        return compte <= limite;
    }
}
