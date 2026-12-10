using Finance.Domain.Caisse;

namespace Finance.Application.Abstractions;

public interface ISessionCaisseRepository
{
    void Add(SessionDeCaisse session);

    Task<SessionDeCaisse?> GetAsync(SessionDeCaisseId id, CancellationToken cancellationToken);

    Task<SessionDeCaisse?> OuverteDuCaissierAsync(Guid caissier, CancellationToken cancellationToken);

    Task<bool> PosteOuvertAsync(PosteCaisse poste, CancellationToken cancellationToken);
}
