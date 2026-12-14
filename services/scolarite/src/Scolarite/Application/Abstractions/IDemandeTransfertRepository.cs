using Scolarite.Domain.Eleves;
using Scolarite.Domain.Mobilite;

namespace Scolarite.Application.Abstractions;

/// <summary>Demandes entre deux écoles : visibles de l'école d'origine et de l'école d'accueil.</summary>
public interface IDemandeTransfertRepository
{
    void Add(DemandeTransfert demande);

    Task<DemandeTransfert?> GetAsync(DemandeTransfertId id, CancellationToken cancellationToken);

    /// <summary>Départs d'un élève de l'école courante, des plus récents aux plus anciens.</summary>
    Task<IReadOnlyList<DemandeTransfert>> DepartsDeLEleveAsync(EleveId eleve, CancellationToken cancellationToken);

    /// <summary>Départs et arrivées de l'école courante, des plus récents aux plus anciens.</summary>
    Task<IReadOnlyList<DemandeTransfert>> DeLEcoleAsync(CancellationToken cancellationToken);
}
