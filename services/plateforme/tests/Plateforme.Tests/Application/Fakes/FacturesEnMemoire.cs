using BuildingBlocks.Testing;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.FacturationSaas;

namespace Plateforme.Tests.Application.Fakes;

public sealed class FacturesEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<FactureSaas, FactureSaasId>(u), IFactureSaasRepository
{
    public Task<IReadOnlyList<FactureSaas>> EchuesAsync(DateOnly date, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(f => f.Statut == StatutFactureSaas.Emise && f.Echeance < date));

    private int _sequence;

    public Task<int> ProchaineSequenceAsync(int annee, CancellationToken cancellationToken) => Task.FromResult(++_sequence);
}
