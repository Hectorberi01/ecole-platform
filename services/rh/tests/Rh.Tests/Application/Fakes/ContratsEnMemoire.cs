using BuildingBlocks.Testing;
using Rh.Application.Abstractions;
using Rh.Domain.Contrats;
using Rh.Domain.Personnel;

namespace Rh.Tests.Application.Fakes;

public sealed class ContratsEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<Contrat, ContratId>(u), IContratRepository
{
    public Task<Contrat?> EnCoursAsync(EmployeId employe, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(c => c.Employe == employe && c.Statut == StatutContrat.EnCours).SingleOrDefault());
}
