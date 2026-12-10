using BuildingBlocks.Domain;
using BuildingBlocks.Testing;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.EcolesClientes;

namespace Plateforme.Tests.Application.Fakes;

public sealed class EcolesClientesEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<EcoleCliente, EcoleId>(u), IEcoleClienteRepository
{
    public Task<IReadOnlyList<EcoleCliente>> EssaisExpiresAsync(DateOnly date, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(e => e.EssaiExpire(date)));
}
