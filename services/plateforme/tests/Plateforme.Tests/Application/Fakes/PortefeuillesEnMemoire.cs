using BuildingBlocks.Domain;
using BuildingBlocks.Testing;
using Plateforme.Application.Abstractions;
using Plateforme.Domain.CreditsSms;

namespace Plateforme.Tests.Application.Fakes;

public sealed class PortefeuillesEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<PortefeuilleSms, PortefeuilleSmsId>(u), IPortefeuilleSmsRepository
{
    public Task<PortefeuilleSms?> DeLEcoleAsync(EcoleId ecole, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(p => p.Ecole == ecole).SingleOrDefault());
}
