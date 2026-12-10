using BuildingBlocks.Testing;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Mobilite;

namespace Scolarite.Tests.Application.Fakes;

public sealed class IdentitesEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<IdentiteEleve, IdentiteEleveId>(u), IIdentiteEleveRepository
{
    public Task<IReadOnlyList<IdentiteEleve>> ParEmpreinteAsync(EmpreinteDedoublonnage empreinte, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(i => i.Empreintes.Contains(empreinte)));
}
