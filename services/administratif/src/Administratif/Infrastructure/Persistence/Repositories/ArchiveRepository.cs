using Administratif.Application.Abstractions;
using Administratif.Domain.Archives;
using Microsoft.EntityFrameworkCore;

namespace Administratif.Infrastructure.Persistence.Repositories;

internal sealed class ArchiveRepository(AdministratifDbContext db) : IArchiveRepository
{
    public void Add(DossierArchive dossier) => db.Set<DossierArchive>().Add(dossier);

    public Task<DossierArchive?> DeLEleveAsync(Guid eleve, CancellationToken cancellationToken) =>
        db.Set<DossierArchive>().SingleOrDefaultAsync(d => d.Eleve == eleve, cancellationToken);
}
