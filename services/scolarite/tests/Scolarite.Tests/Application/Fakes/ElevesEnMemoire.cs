using BuildingBlocks.Testing;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Eleves;
using Scolarite.Domain.Familles;

namespace Scolarite.Tests.Application.Fakes;

public sealed class ElevesEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<Eleve, EleveId>(u), IEleveRepository
{
    public Task<IReadOnlyList<Eleve>> DuTuteurAsync(TuteurId tuteur, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(e => e.Tuteurs.Any(t => t.Id == tuteur)));
}
