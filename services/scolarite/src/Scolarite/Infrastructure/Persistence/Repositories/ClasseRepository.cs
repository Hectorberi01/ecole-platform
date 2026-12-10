using Microsoft.EntityFrameworkCore;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Infrastructure.Persistence.Repositories;

internal sealed class ClasseRepository(ScolariteDbContext db) : IClasseRepository
{
    public void Add(Classe classe) => db.Set<Classe>().Add(classe);

    public Task<Classe?> GetAsync(ClasseId id, CancellationToken cancellationToken) => db.Set<Classe>().SingleOrDefaultAsync(c => c.Id == id, cancellationToken);
}
