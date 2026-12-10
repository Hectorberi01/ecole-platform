using Administratif.Application.Abstractions;
using Administratif.Domain.Documents;
using Microsoft.EntityFrameworkCore;

namespace Administratif.Infrastructure.Persistence.Repositories;

internal sealed class DemandeDocumentRepository(AdministratifDbContext db) : IDemandeDocumentRepository
{
    public void Add(DemandeDocument demande) => db.Set<DemandeDocument>().Add(demande);

    public Task<DemandeDocument?> GetAsync(DemandeDocumentId id, CancellationToken cancellationToken) =>
        db.Set<DemandeDocument>().SingleOrDefaultAsync(d => d.Id == id, cancellationToken);
}
