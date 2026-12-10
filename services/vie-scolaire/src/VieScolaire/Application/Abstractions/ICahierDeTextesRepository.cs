using VieScolaire.Domain.CahierDeTextes;

namespace VieScolaire.Application.Abstractions;

public interface ICahierDeTextesRepository
{
    void Add(EntreeCahierDeTextes entree);
}
