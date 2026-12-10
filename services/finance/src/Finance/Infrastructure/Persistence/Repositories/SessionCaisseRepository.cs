using Finance.Application.Abstractions;
using Finance.Domain.Caisse;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Persistence.Repositories;

internal sealed class SessionCaisseRepository(FinanceDbContext db) : ISessionCaisseRepository
{
    public void Add(SessionDeCaisse session) => db.Set<SessionDeCaisse>().Add(session);

    public Task<SessionDeCaisse?> GetAsync(SessionDeCaisseId id, CancellationToken cancellationToken) =>
        db.Set<SessionDeCaisse>().SingleOrDefaultAsync(s => s.Id == id, cancellationToken);

    public Task<SessionDeCaisse?> OuverteDuCaissierAsync(Guid caissier, CancellationToken cancellationToken) =>
        db.Set<SessionDeCaisse>().SingleOrDefaultAsync(s => s.Caissier == caissier && s.Statut == StatutSessionCaisse.Ouverte, cancellationToken);

    public Task<bool> PosteOuvertAsync(PosteCaisse poste, CancellationToken cancellationToken) =>
        db.Set<SessionDeCaisse>().AnyAsync(s => s.Poste == poste && s.Statut == StatutSessionCaisse.Ouverte, cancellationToken);
}
