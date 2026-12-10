using Scolarite.Domain.Mobilite;

namespace Scolarite.Application.Abstractions;

/// <summary>Demandes entre deux écoles : visibles de l'école d'origine et de l'école d'accueil.</summary>
public interface IDemandeTransfertRepository
{
    void Add(DemandeTransfert demande);

    Task<DemandeTransfert?> GetAsync(DemandeTransfertId id, CancellationToken cancellationToken);
}
