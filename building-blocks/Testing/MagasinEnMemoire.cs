using System.Collections.Concurrent;
using System.Runtime.CompilerServices;

namespace BuildingBlocks.Testing;

/// <summary>Données des dépôts en mémoire. Partagé entre les requêtes HTTP d'un hôte de test (singleton).</summary>
public sealed class MagasinEnMemoire
{
    private readonly ConcurrentDictionary<Type, object> _tables = new();
    private readonly ConditionalWeakTable<object, StrongBox<uint>> _versions = new();
    private uint _xmin;

    /// <summary>Version simulée (xmin) : 0 tant que l'agrégat n'est pas enregistré.</summary>
    public uint Version(object agregat) => _versions.TryGetValue(agregat, out var v) ? v.Value : 0;

    /// <summary>Comme PostgreSQL : chaque écriture de la ligne donne un nouveau xmin.</summary>
    public uint Ecrire(object agregat)
    {
        var suivant = Interlocked.Increment(ref _xmin);
        _versions.AddOrUpdate(agregat, new StrongBox<uint>(suivant));
        return suivant;
    }

    public Dictionary<TId, TAgregat> Table<TAgregat, TId>()
        where TId : notnull =>
        (Dictionary<TId, TAgregat>)_tables.GetOrAdd(typeof(Dictionary<TId, TAgregat>), _ => new Dictionary<TId, TAgregat>());
}
