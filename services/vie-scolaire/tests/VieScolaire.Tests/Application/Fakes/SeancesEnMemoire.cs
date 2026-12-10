using BuildingBlocks.Testing;
using VieScolaire.Application.Abstractions;
using VieScolaire.Domain.EmploiDuTemps;

namespace VieScolaire.Tests.Application.Fakes;

public sealed class SeancesEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<Seance, SeanceId>(u), ISeanceRepository
{
    public Task<bool> ExisteAsync(Guid classe, DateOnly date, TimeOnly debut, CancellationToken cancellationToken) =>
        Task.FromResult(Tous.Any(s => s.Classe == classe && s.Date == date && s.Horaire.Debut == debut));
}
