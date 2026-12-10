using BuildingBlocks.Domain;
using Plateforme.Domain.FacturationSaas;

namespace Plateforme.Application.Abstractions;

public interface IEffectifFactureRepository
{
    void Add(EffectifFacture effectif);

    Task<EffectifFacture?> GetAsync(EcoleId ecole, Guid anneeScolaire, CancellationToken cancellationToken);

    /// <summary>Effectif de l'année scolaire la plus récente de l'école.</summary>
    Task<EffectifFacture?> DernierAsync(EcoleId ecole, CancellationToken cancellationToken);
}
