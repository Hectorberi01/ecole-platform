using BuildingBlocks.Testing;
using VieScolaire.Application.Abstractions;
using VieScolaire.Domain.EmploiDuTemps;
using VieScolaire.Domain.Presences;

namespace VieScolaire.Tests.Application.Fakes;

public sealed class AbsencesEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<Absence, AbsenceId>(u), IAbsenceRepository
{
    public Task<Absence?> DeLaSeanceAsync(SeanceId seance, Guid eleve, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(a => a.Seance == seance && a.Eleve == eleve).SingleOrDefault());
}
