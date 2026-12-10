using Evaluation.Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Evaluation.Infrastructure.Persistence.Referentiel;

/// <summary>Copies locales alimentées par les événements (l'inbox enregistre ; chaque écriture est idempotente).</summary>
internal sealed class ReferentielLocal(EvaluationDbContext db) : IReferentielLocal, IAlimentationReferentiel
{
    public async Task EnregistrerClasseAsync(Guid classe, Guid anneeScolaire, string niveau, string? serie, CancellationToken cancellationToken)
    {
        if (await db.Set<ClasseConnue>().FindAsync([classe], cancellationToken) is null)
        {
            db.Set<ClasseConnue>().Add(new ClasseConnue(classe, anneeScolaire, niveau, serie));
        }
    }

    public async Task InscrireAsync(Guid classe, Guid eleve, CancellationToken cancellationToken)
    {
        if (await db.Set<EleveDeClasse>().FindAsync([classe, eleve], cancellationToken) is null)
        {
            db.Set<EleveDeClasse>().Add(new EleveDeClasse(classe, eleve));
        }
    }

    public async Task AffecterAsync(Guid affectation, Guid? utilisateur, Guid classe, string matiere, CancellationToken cancellationToken)
    {
        if (await db.Set<AffectationConnue>().FindAsync([affectation], cancellationToken) is null)
        {
            db.Set<AffectationConnue>().Add(new AffectationConnue(affectation, utilisateur, classe, matiere));
        }
    }

    public async Task RetirerAffectationAsync(Guid affectation, CancellationToken cancellationToken)
    {
        if (await db.Set<AffectationConnue>().FindAsync([affectation], cancellationToken) is { } connue)
        {
            db.Set<AffectationConnue>().Remove(connue);
        }
    }

    public async Task EnregistrerDepartAsync(Guid demandeTransfert, Guid ecoleOrigine, Guid eleveOrigine, CancellationToken cancellationToken)
    {
        if (await db.Set<DepartTransfert>().FindAsync([demandeTransfert], cancellationToken) is null)
        {
            db.Set<DepartTransfert>().Add(new DepartTransfert(demandeTransfert, ecoleOrigine, eleveOrigine));
        }
    }

    public async Task<ClasseLocale?> ClasseAsync(Guid classe, CancellationToken cancellationToken) =>
        await db.Set<ClasseConnue>().Where(c => c.Id == classe).Select(c => new ClasseLocale(c.Id, c.Annee, c.Niveau, c.Serie)).SingleOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<Guid>> ElevesAsync(Guid classe, CancellationToken cancellationToken) =>
        await db.Set<EleveDeClasse>().Where(e => e.Classe == classe).Select(e => e.Eleve).ToListAsync(cancellationToken);

    public Task<bool> EstAffecteAsync(Guid utilisateur, Guid classe, string matiere, CancellationToken cancellationToken) =>
        db.Set<AffectationConnue>().AnyAsync(a => a.Utilisateur == utilisateur && a.Classe == classe && a.Matiere == matiere, cancellationToken);

    public async Task<(Guid Ecole, Guid Eleve)?> OrigineDuTransfertAsync(Guid demandeTransfert, CancellationToken cancellationToken)
    {
        var depart = await db.Set<DepartTransfert>().AsNoTracking().SingleOrDefaultAsync(d => d.Id == demandeTransfert, cancellationToken);
        return depart is null ? null : (depart.EcoleOrigine, depart.EleveOrigine);
    }
}
