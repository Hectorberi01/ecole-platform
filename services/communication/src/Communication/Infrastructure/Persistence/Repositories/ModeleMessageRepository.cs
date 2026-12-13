using Communication.Application.Abstractions;
using Communication.Domain.Modeles;
using Microsoft.EntityFrameworkCore;

namespace Communication.Infrastructure.Persistence.Repositories;

internal sealed class ModeleMessageRepository(CommunicationDbContext db) : IModeleMessageRepository
{
    public void Add(ModeleMessage modele) => db.Set<ModeleMessage>().Add(modele);

    public Task<ModeleMessage?> PourAsync(EvenementDeclencheur evenement, Langue langue, CancellationToken cancellationToken) =>
        db.Set<ModeleMessage>().SingleOrDefaultAsync(m => m.Evenement == evenement && m.Langue == langue, cancellationToken);

    public async Task<IReadOnlyList<ModeleMessage>> DeLEcoleAsync(CancellationToken cancellationToken) =>
        await db.Set<ModeleMessage>().ToListAsync(cancellationToken);
}
