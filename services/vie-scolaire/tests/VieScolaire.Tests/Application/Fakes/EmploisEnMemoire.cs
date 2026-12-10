using BuildingBlocks.Testing;
using VieScolaire.Application.Abstractions;
using VieScolaire.Domain.EmploiDuTemps;
using Edt = VieScolaire.Domain.EmploiDuTemps.EmploiDuTemps;

namespace VieScolaire.Tests.Application.Fakes;

public sealed class EmploisEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<Edt, EmploiDuTempsId>(u), IEmploiDuTempsRepository
{
    public Task<Edt?> DeLaClasseAsync(Guid classe, Guid anneeScolaire, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(e => e.Classe == classe && e.AnneeScolaire == anneeScolaire).SingleOrDefault());

    public Task<IReadOnlyList<Edt>> PubliesAsync(CancellationToken cancellationToken) => Task.FromResult(Ou(e => e.PublieLe is not null));
}
