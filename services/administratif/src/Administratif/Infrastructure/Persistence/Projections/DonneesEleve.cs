using Administratif.Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Administratif.Infrastructure.Persistence.Projections;

/// <summary>Champs figés dans un document : Nom (en capitales), Prenoms, Matricule et Classe quand elle est connue.</summary>
internal sealed class DonneesEleve(AdministratifDbContext db) : IDonneesEleve
{
    public async Task<IReadOnlyDictionary<string, string>?> ChampsAsync(Guid eleve, CancellationToken cancellationToken)
    {
        var connu = await db.Set<EleveConnu>().AsNoTracking().SingleOrDefaultAsync(e => e.Id == eleve, cancellationToken);
        if (connu?.Nom is null || connu.Prenoms is null || connu.Matricule is null)
        {
            return null;
        }

        var champs = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Nom"] = connu.Nom.ToUpperInvariant(),
            ["Prenoms"] = connu.Prenoms,
            ["Matricule"] = connu.Matricule,
        };
        if (connu.Classe is { } classe && await db.Set<ClasseConnue>().Where(c => c.Id == classe).Select(c => c.Nom).SingleOrDefaultAsync(cancellationToken) is { } nom)
        {
            champs["Classe"] = nom;
        }

        return champs;
    }
}
