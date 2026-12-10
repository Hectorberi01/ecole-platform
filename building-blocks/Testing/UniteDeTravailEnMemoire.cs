using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Events;
using BuildingBlocks.Application.Concurrence;
using BuildingBlocks.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Testing;

/// <summary>Comme l'intercepteur EF : distribue les événements de domaine des agrégats suivis à l'enregistrement.</summary>
public sealed class UniteDeTravailEnMemoire(IServiceProvider services) : IUnitOfWork
{
    private readonly HashSet<IHasDomainEvents> _suivis = [];
    private readonly HashSet<IHasDomainEvents> _nouveaux = [];

    public int Enregistrements { get; private set; }

    /// <summary>Magasin partagé s'il est enregistré (hôte HTTP de test), sinon propre à cette unité de travail.</summary>
    public MagasinEnMemoire Magasin { get; } = services.GetService<MagasinEnMemoire>() ?? new MagasinEnMemoire();

    public void Suivre(IHasDomainEvents agregat)
    {
        if (services.GetService<VersionAttendue>() is { } attendue)
        {
            CibleDeVersion.VerifierAuChargement(attendue, agregat, Magasin.Version(agregat));
        }

        _suivis.Add(agregat);
    }

    /// <summary>Agrégat ajouté : sa version passe à 1 à l'enregistrement, comme avec EF.</summary>
    public void SuivreNouveau(IHasDomainEvents agregat)
    {
        _suivis.Add(agregat);
        _nouveaux.Add(agregat);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        AvancerLesVersions();
        var dispatcher = services.GetRequiredService<IDomainEventDispatcher>();
        while (true)
        {
            var evenements = _suivis.SelectMany(a => a.DomainEvents).ToList();
            if (evenements.Count == 0)
            {
                break;
            }

            foreach (var agregat in _suivis)
            {
                agregat.ClearDomainEvents();
            }

            await dispatcher.DispatchAsync(evenements, cancellationToken);
        }

        Enregistrements++;
        return 0;
    }

    /// <summary>Comme la persistance : un agrégat qui a levé des événements est modifié ; If-Match vérifié sur la cible.</summary>
    private void AvancerLesVersions()
    {
        var modifies = _suivis.Where(a => a.DomainEvents.Count > 0 || _nouveaux.Contains(a)).ToList();
        var attendue = services.GetService<VersionAttendue>();
        var cible = attendue is null ? null : CibleDeVersion.Choisir(attendue, modifies, a => a);
        if (attendue is not null && cible is not null && !_nouveaux.Contains(cible))
        {
            CibleDeVersion.Verifier(attendue, Magasin.Version(cible));
        }

        _nouveaux.Clear();
        foreach (var agregat in modifies)
        {
            var version = Magasin.Ecrire(agregat);
            if (ReferenceEquals(agregat, cible))
            {
                attendue!.Constater(version);
            }
        }
    }
}
