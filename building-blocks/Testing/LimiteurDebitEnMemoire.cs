using System.Collections.Concurrent;
using BuildingBlocks.Adapters.Redis;

namespace BuildingBlocks.Testing;

/// <summary>Limiteur à fenêtre fixe en mémoire (remplace Redis dans les tests d'API).</summary>
public sealed class LimiteurDebitEnMemoire(TimeProvider temps) : ILimiteurDebit
{
    private readonly ConcurrentDictionary<string, (DateTimeOffset Fin, int Compte)> _fenetres = new(StringComparer.Ordinal);

    public Task<bool> AutoriserAsync(string cle, int limite, TimeSpan fenetre)
    {
        var maintenant = temps.GetUtcNow();
        var etat = _fenetres.AddOrUpdate(
            cle,
            _ => (maintenant + fenetre, 1),
            (_, e) => e.Fin <= maintenant ? (maintenant + fenetre, 1) : (e.Fin, e.Compte + 1));
        return Task.FromResult(etat.Compte <= limite);
    }
}
