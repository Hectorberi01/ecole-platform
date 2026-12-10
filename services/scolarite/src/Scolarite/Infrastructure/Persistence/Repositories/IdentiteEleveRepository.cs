using Microsoft.EntityFrameworkCore;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Mobilite;

namespace Scolarite.Infrastructure.Persistence.Repositories;

internal sealed class IdentiteEleveRepository(ScolariteDbContext db) : IIdentiteEleveRepository
{
    public void Add(IdentiteEleve identite) => db.Set<IdentiteEleve>().Add(identite);

    public Task<IdentiteEleve?> GetAsync(IdentiteEleveId id, CancellationToken cancellationToken) =>
        db.Set<IdentiteEleve>().SingleOrDefaultAsync(i => i.Id == id, cancellationToken);

    public async Task<IReadOnlyList<IdentiteEleve>> ParEmpreinteAsync(EmpreinteDedoublonnage empreinte, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(empreinte);
        return await db.Set<IdentiteEleve>().Where(i => i.Empreintes.Any(e => e.Valeur == empreinte.Valeur)).ToListAsync(cancellationToken);
    }
}
