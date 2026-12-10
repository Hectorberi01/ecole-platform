using BuildingBlocks.Domain;
using Plateforme.Domain.Abonnements;

namespace Plateforme.Application.Abstractions;

public interface IAbonnementRepository
{
    void Add(Abonnement abonnement);

    Task<Abonnement?> GetAsync(AbonnementId id, CancellationToken cancellationToken);

    /// <summary>Abonnement actif ou suspendu de l'école (jamais plus d'un).</summary>
    Task<Abonnement?> EnCoursAsync(EcoleId ecole, CancellationToken cancellationToken);

    /// <summary>Abonnements actifs dont la période en cours n'est pas encore facturée à cette date.</summary>
    Task<IReadOnlyList<Abonnement>> AFacturerAsync(DateOnly date, CancellationToken cancellationToken);
}
