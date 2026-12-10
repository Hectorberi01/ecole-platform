using Finance.Application.Abstractions;
using Finance.Domain.Encaissement;
using Microsoft.EntityFrameworkCore;

namespace Finance.Infrastructure.Persistence.Repositories;

internal sealed class PaiementRepository(FinanceDbContext db) : IPaiementRepository
{
    public void Add(Paiement paiement) => db.Set<Paiement>().Add(paiement);

    public Task<Paiement?> GetAsync(PaiementId id, CancellationToken cancellationToken) =>
        db.Set<Paiement>().SingleOrDefaultAsync(p => p.Id == id, cancellationToken);

    public Task<Paiement?> ParNumeroRecuAsync(string numero, CancellationToken cancellationToken) =>
        db.Set<Paiement>().SingleOrDefaultAsync(p => p.Recu != null && p.Recu.Numero == NumeroRecu.FromValue(numero), cancellationToken);

    public async Task<IReadOnlyList<Paiement>> MobileMoneyEnAttenteAsync(DateTimeOffset initiesAvant, CancellationToken cancellationToken) =>
        await db.Set<Paiement>().Where(p => p.Mode == ModePaiement.MobileMoney && p.Statut == StatutPaiement.Initie && p.InitieLe < initiesAvant).ToListAsync(cancellationToken);
}
