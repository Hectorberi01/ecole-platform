using Evaluation.Domain.Notes;

namespace Evaluation.Application.Abstractions;

public interface IDemandeModificationNoteRepository
{
    void Add(DemandeModificationNote demande);

    Task<DemandeModificationNote?> GetAsync(DemandeModificationNoteId id, CancellationToken cancellationToken);
}
