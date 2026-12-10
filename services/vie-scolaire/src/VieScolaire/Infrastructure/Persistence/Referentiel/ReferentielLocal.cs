using Microsoft.EntityFrameworkCore;
using VieScolaire.Application.Abstractions;

namespace VieScolaire.Infrastructure.Persistence.Referentiel;

internal sealed class ReferentielLocal(VieScolaireDbContext db) : IReferentielLocal, IAlimentationReferentiel
{
    public async Task AffecterAsync(Guid affectation, Guid employe, Guid? utilisateur, Guid classe, string matiere, CancellationToken cancellationToken)
    {
        if (await db.Set<AffectationConnue>().FindAsync([affectation], cancellationToken) is null)
        {
            db.Set<AffectationConnue>().Add(new AffectationConnue(affectation, employe, utilisateur, classe, matiere));
        }
    }

    public async Task RetirerAffectationAsync(Guid affectation, CancellationToken cancellationToken)
    {
        if (await db.Set<AffectationConnue>().FindAsync([affectation], cancellationToken) is { } connue)
        {
            db.Set<AffectationConnue>().Remove(connue);
        }
    }

    public async Task InscrireAsync(Guid classe, Guid eleve, CancellationToken cancellationToken)
    {
        if (await db.Set<EleveConnu>().FindAsync([eleve], cancellationToken) is { } connu)
        {
            connu.Classe = classe;
            return;
        }

        db.Set<EleveConnu>().Add(new EleveConnu(eleve, classe));
    }

    public async Task RetirerEleveAsync(Guid eleve, CancellationToken cancellationToken)
    {
        if (await db.Set<EleveConnu>().FindAsync([eleve], cancellationToken) is { } connu)
        {
            db.Set<EleveConnu>().Remove(connu);
        }
    }

    public async Task<Guid?> ClasseDeLEleveAsync(Guid eleve, CancellationToken cancellationToken) =>
        await db.Set<EleveConnu>().Where(e => e.Id == eleve).Select(e => (Guid?)e.Classe).SingleOrDefaultAsync(cancellationToken);

    public async Task<Guid?> EmployeDuCompteAsync(Guid utilisateur, CancellationToken cancellationToken) =>
        await db.Set<AffectationConnue>().Where(a => a.Utilisateur == utilisateur).Select(a => (Guid?)a.Employe).FirstOrDefaultAsync(cancellationToken);
}
