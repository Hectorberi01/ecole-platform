using VieScolaire.Application.Abstractions;
using VieScolaire.Domain.CahierDeTextes;

namespace VieScolaire.Infrastructure.Persistence.Repositories;

internal sealed class CahierDeTextesRepository(VieScolaireDbContext db) : ICahierDeTextesRepository
{
    public void Add(EntreeCahierDeTextes entree) => db.Set<EntreeCahierDeTextes>().Add(entree);
}
