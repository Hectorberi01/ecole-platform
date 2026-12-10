using BuildingBlocks.Domain;
using Microsoft.EntityFrameworkCore;
using Scolarite.Application.Abstractions;

namespace Scolarite.Infrastructure.Persistence.Annuaire;

internal sealed class AnnuaireEcoles(ScolariteDbContext db) : IAnnuaireEcoles
{
    public Task<bool> ExisteAsync(EcoleId ecole, CancellationToken cancellationToken) =>
        db.Set<EcoleConnue>().AnyAsync(e => e.Id == ecole, cancellationToken);

    public async Task<bool> MemeGroupeAsync(EcoleId une, EcoleId autre, CancellationToken cancellationToken)
    {
        var groupes = await db.Set<EcoleConnue>().Where(e => e.Id == une || e.Id == autre).Select(e => e.Groupe).ToListAsync(cancellationToken);
        return groupes.Count == 2 && groupes[0] is not null && groupes[0] == groupes[1];
    }
}
