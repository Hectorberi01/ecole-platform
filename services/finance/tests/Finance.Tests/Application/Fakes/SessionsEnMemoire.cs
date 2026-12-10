using BuildingBlocks.Testing;
using Finance.Application.Abstractions;
using Finance.Domain.Caisse;

namespace Finance.Tests.Application.Fakes;

public sealed class SessionsEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<SessionDeCaisse, SessionDeCaisseId>(u), ISessionCaisseRepository
{
    public Task<SessionDeCaisse?> OuverteDuCaissierAsync(Guid caissier, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(s => s.Caissier == caissier && s.Statut == StatutSessionCaisse.Ouverte).SingleOrDefault());

    public Task<bool> PosteOuvertAsync(PosteCaisse poste, CancellationToken cancellationToken) =>
        Task.FromResult(Tous.Any(s => s.Poste == poste && s.Statut == StatutSessionCaisse.Ouverte));
}
