using BuildingBlocks.Testing;
using Finance.Application.Abstractions;
using Finance.Domain.Encaissement;

namespace Finance.Tests.Application.Fakes;

public sealed class PaiementsEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<Paiement, PaiementId>(u), IPaiementRepository
{
    public Task<IReadOnlyList<Paiement>> MobileMoneyEnAttenteAsync(DateTimeOffset initiesAvant, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(p => p.Mode == ModePaiement.MobileMoney && p.Statut == StatutPaiement.Initie && p.InitieLe < initiesAvant));

    public Task<Paiement?> ParNumeroRecuAsync(string numero, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(p => p.Recu?.Numero.Valeur == numero).SingleOrDefault());
}
