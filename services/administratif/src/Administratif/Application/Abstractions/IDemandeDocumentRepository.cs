using Administratif.Domain.Documents;

namespace Administratif.Application.Abstractions;

public interface IDemandeDocumentRepository
{
    void Add(DemandeDocument demande);

    Task<DemandeDocument?> GetAsync(DemandeDocumentId id, CancellationToken cancellationToken);

    /// <summary>Demandes d'un élève, des plus récentes aux plus anciennes.</summary>
    Task<IReadOnlyList<DemandeDocument>> DeLEleveAsync(Guid eleve, CancellationToken cancellationToken);
}
