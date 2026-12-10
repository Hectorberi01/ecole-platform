using Administratif.Domain.Documents;

namespace Administratif.Application.Abstractions;

public interface IDemandeDocumentRepository
{
    void Add(DemandeDocument demande);

    Task<DemandeDocument?> GetAsync(DemandeDocumentId id, CancellationToken cancellationToken);
}
