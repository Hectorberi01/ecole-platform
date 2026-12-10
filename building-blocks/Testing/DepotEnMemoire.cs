using BuildingBlocks.Domain;

namespace BuildingBlocks.Testing;

/// <summary>Base des dépôts en mémoire : les agrégats ajoutés ou relus sont suivis par l'unité de travail.</summary>
public class DepotEnMemoire<TAgregat, TId>(UniteDeTravailEnMemoire uniteDeTravail)
    where TAgregat : AggregateRoot<TId>
    where TId : notnull
{
    private readonly Dictionary<TId, TAgregat> _agregats = uniteDeTravail.Magasin.Table<TAgregat, TId>();

    public IReadOnlyCollection<TAgregat> Tous => _agregats.Values;

    public void Add(TAgregat agregat)
    {
        ArgumentNullException.ThrowIfNull(agregat);
        _agregats[agregat.Id] = agregat;
        uniteDeTravail.SuivreNouveau(agregat);
    }

    public Task<TAgregat?> GetAsync(TId id, CancellationToken cancellationToken)
    {
        var agregat = _agregats.GetValueOrDefault(id);
        if (agregat is not null)
        {
            uniteDeTravail.Suivre(agregat);
        }

        return Task.FromResult(agregat);
    }

    /// <summary>Suppression en masse (purges) : renvoie le nombre d'agrégats retirés.</summary>
    public int RetirerOu(Func<TAgregat, bool> filtre)
    {
        var retires = _agregats.Values.Where(filtre).Select(a => a.Id).ToList();
        retires.ForEach(id => _agregats.Remove(id));
        return retires.Count;
    }

    /// <summary>Recherche suivie (les agrégats trouvés pourront lever des événements).</summary>
    public IReadOnlyList<TAgregat> Ou(Func<TAgregat, bool> filtre)
    {
        var trouves = _agregats.Values.Where(filtre).ToList();
        trouves.ForEach(uniteDeTravail.Suivre);
        return trouves;
    }
}
