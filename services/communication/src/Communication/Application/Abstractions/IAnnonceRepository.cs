using Communication.Domain.Annonces;

namespace Communication.Application.Abstractions;

public interface IAnnonceRepository
{
    void Add(Annonce annonce);
}
