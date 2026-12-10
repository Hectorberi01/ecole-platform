using Communication.Application.Abstractions;
using Communication.Domain.Annonces;

namespace Communication.Infrastructure.Persistence.Repositories;

internal sealed class AnnonceRepository(CommunicationDbContext db) : IAnnonceRepository
{
    public void Add(Annonce annonce) => db.Set<Annonce>().Add(annonce);
}
