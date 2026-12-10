using Evaluation.Application.Abstractions;
using Evaluation.Domain.Notes;
using Microsoft.EntityFrameworkCore;

namespace Evaluation.Infrastructure.Persistence.Repositories;

internal sealed class DemandeModificationNoteRepository(EvaluationDbContext db) : IDemandeModificationNoteRepository
{
    public void Add(DemandeModificationNote demande) => db.Set<DemandeModificationNote>().Add(demande);

    public Task<DemandeModificationNote?> GetAsync(DemandeModificationNoteId id, CancellationToken cancellationToken) =>
        db.Set<DemandeModificationNote>().SingleOrDefaultAsync(d => d.Id == id, cancellationToken);
}
