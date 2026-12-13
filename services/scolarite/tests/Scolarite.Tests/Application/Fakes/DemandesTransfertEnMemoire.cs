using BuildingBlocks.Testing;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Eleves;
using Scolarite.Domain.Mobilite;

namespace Scolarite.Tests.Application.Fakes;

public sealed class DemandesTransfertEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<DemandeTransfert, DemandeTransfertId>(u), IDemandeTransfertRepository
{
    public Task<IReadOnlyList<DemandeTransfert>> DepartsDeLEleveAsync(EleveId eleve, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<DemandeTransfert>>(Ou(d => d.EleveOrigine == eleve).OrderByDescending(d => d.DemandeeLe).ToList());
}
