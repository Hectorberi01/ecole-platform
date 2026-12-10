using Microsoft.EntityFrameworkCore;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Eleves;
using Scolarite.Domain.Inscriptions;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Infrastructure.Persistence.Repositories;

internal sealed class InscriptionRepository(ScolariteDbContext db) : IInscriptionRepository
{
    public void Add(Inscription inscription) => db.Set<Inscription>().Add(inscription);

    public Task<Inscription?> GetAsync(InscriptionId id, CancellationToken cancellationToken) =>
        db.Set<Inscription>().SingleOrDefaultAsync(i => i.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Inscription>> DeLEleveAsync(EleveId eleve, CancellationToken cancellationToken) =>
        await db.Set<Inscription>().Where(i => i.EleveId == eleve).ToListAsync(cancellationToken);

    public Task<int> EffectifEnCoursAsync(ClasseId classe, CancellationToken cancellationToken) =>
        db.Set<Inscription>().CountAsync(i => i.ClasseId == classe && (i.Statut == StatutInscription.Demandee || i.Statut == StatutInscription.Validee), cancellationToken);

    public async Task<IReadOnlyList<EleveId>> ElevesFacturablesAsync(AnneeScolaireId annee, CancellationToken cancellationToken) =>
        await db.Set<Inscription>()
            .Where(i => i.AnneeScolaireId == annee && i.ValideeLe != null && i.Statut != StatutInscription.Transferee)
            .Select(i => i.EleveId).Distinct().ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<EleveId>> ElevesTransferesAsync(AnneeScolaireId annee, CancellationToken cancellationToken) =>
        await db.Set<Inscription>()
            .Where(i => i.AnneeScolaireId == annee && i.Statut == StatutInscription.Transferee)
            .Select(i => i.EleveId).Distinct().ToListAsync(cancellationToken);
}
